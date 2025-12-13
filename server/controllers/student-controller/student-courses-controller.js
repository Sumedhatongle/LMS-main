const StudentCourses = require("../../models/StudentCourses.js");

const getCoursesByStudentId = async (req, res) => {
  try {
    const { studentId } = req.params;

    // Validate studentId
    if (!studentId) {
      return res.status(400).json({
        success: false,
        message: "Student ID is required!",
      });
    }

    const studentBoughtCourses = await StudentCourses.findOne({ userId: studentId });

    if (!studentBoughtCourses || !studentBoughtCourses.courses) {
      return res.status(404).json({
        success: false,
        message: "No courses found for this student.",
        data: [],
      });
    }

    res.status(200).json({
      success: true,
      data: studentBoughtCourses.courses || [],
    });
  } catch (error) {
    console.error("Error fetching student courses:", error);
    res.status(500).json({
      success: false,
      message: "An internal server error occurred. Please try again later.",
    });
  }
};

module.exports = { getCoursesByStudentId };
