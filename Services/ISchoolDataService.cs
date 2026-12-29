using FcmsPortal.Enums;
using FcmsPortal.Models;
using FcmsPortalUI.DTOs;
using Microsoft.AspNetCore.Components.Forms;

namespace FcmsPortalUI.Services
{
    public interface ISchoolDataService
    {
        #region School
        School AddSchool(School school);
        bool HasSchool();
        bool HasPrincipal();
        Task UpdateSchoolAsync(School updatedSchool);
        School? GetSchoolBasicInfo();
        School? GetSchoolForSettings();
        #endregion

        #region Staff
        Staff AddStaff(Staff staff);
        IEnumerable<Staff> GetStaff();
        Staff? GetStaffById(int id);
        Staff? GetStaffByPersonId(int personId);
        List<Staff> GetTeachersByEducationLevel(EducationLevel educationLevel);
        void UpdateStaff(Staff staff);
        bool DeleteStaff(int staffId);
        string? ValidateStaffDeletion(int staffId);
        List<Staff> GetTeachers();
        #endregion

        #region Guardians
        Guardian AddGuardian(Guardian guardian);
        IEnumerable<Guardian> GetGuardians();
        Guardian? GetGuardianById(int id);
        Guardian? GetGuardianByPersonId(int personId);
        Guardian? GetGuardianByStudentId(int studentId);
        void UpdateGuardian(Guardian guardian);
        bool DeleteGuardian(int guardianId);
        #endregion

        #region Students
        Student AddStudent(Student student);
        List<Guardian> GetAllGuardians();
        Student? GetStudentById(int id);
        Student? GetStudentByPersonId(int personId);
        void UpdateStudent(Student student);
        void RemoveStudentFromAllLearningPaths(Student student);
        Task<bool> DeleteStudentAsync(int studentId);
        string? ValidateGuardianDeletion(int guardianId);
        List<Student> GetStudentsByLevel(EducationLevel educationLevel, ClassLevel classLevel);
        #endregion

        #region Learning Paths
        LearningPath AddLearningPath(LearningPath learningPath);
        void RemoveStudentFromLearningPath(LearningPath learningPath, Student student);
        List<LearningPath> GetLearningPathsForPeriod(int academicPeriodId);
        List<SchoolFees> GetSchoolFeesForPeriodStudents(int academicPeriodId);
        List<SchoolFees> GetSchoolFeesForLearningPath(int learningPathId);
        List<SchoolFees> GetSchoolFeesForStudent(int studentId);
        bool LearningPathCombinationExists(int excludeId, EducationLevel educationLevel, ClassLevel classLevel, int academicPeriodId);
        LearningPath? GetLearningPathForDetails(int id);
        LearningPath? GetLearningPathBasicInfo(int id);
        LearningPath? GetLearningPathForAttendanceReport(int id);
        LearningPath? GetLearningPathForGradeManagement(int id);
        int? GetLearningPathIdForPeriod(ClassLevel classLevel, int academicPeriodId);
        LearningPath? GetLearningPathWithAttendanceForDate(int learningPathId, DateTime sessionDate);
        void UpdateLearningPath(LearningPath learningPath);
        Task<bool> DeleteLearningPathAsync(int id);
        double AddMultipleStudentsToLearningPath(int learningPathId, List<Student> studentsToAdd);
        double AddStudentToLearningPath(int learningPathId, Student student);
        void ApproveLearningPath(int learningPathId);
        #endregion

        #region Calendar & Scheduling
        Task<List<ScheduleEntry>> GetScheduleEntriesInRangeAsync(DateTime start, DateTime end);
        void AddGeneralScheduleEntry(ScheduleEntry scheduleEntry);
        bool UpdateGeneralCalendarScheduleEntry(ScheduleEntry scheduleEntry);
        bool DeleteGeneralCalendarScheduleEntry(int scheduleEntryId);
        #endregion

        #region Class Schedules
        List<ClassScheduleListItem> GetClassScheduleList(ClassLevel classLevel, Semester semester);
        List<ClassScheduleListItem> GetClassSchedulesForWeek(ClassLevel classLevel, Semester semester, DateTime weekStart);
        Task<List<ClassScheduleListItem>> GetClassSchedulesInRangeAsync(DateTime start, DateTime end, ClassLevel classLevel);
        ClassSchedule? GetClassScheduleByClassSessionId(int classSessionId);
        bool IsSessionOnStudentTimetable(int classSessionId, int studentId);
        ClassSchedule CreateClassSchedule(ClassSchedule classSchedule);
        public List<ClassSchedule> CreateClassSchedules(ClassSchedule template, List<DateTime> occurrences);
        public bool UpdateClassSchedule(ClassSchedule classSchedule);
        bool DeleteClassSchedule(int classScheduleId);
        bool PlaceSession(int classScheduleId, int classSessionId);
        bool UnplaceSession(int classScheduleId);
        bool MoveSession(int fromClassScheduleId, int toClassScheduleId);

        #endregion

        #region Class Sessions
        bool UpdateClassSession(ClassSession classSession);
        ClassSession? GetClassSessionById(int classSessionId);
        List<ClassSessionListItem> GetClassSessionList(ClassLevel classLevel, Semester semester);
        ClassSession? GetClassSessionForEdit(int classSessionId);
        int GetNextSessionNumber(ClassLevel classLevel, Semester semester, string course);
        ClassSession AddClassSession(ClassSession classSession);
        void UpdateClassSessionDetails(ClassSession edited);
        Task DeleteClassSessionsAsync(List<int> classSessionIds);
        List<ClassSessionReport> GetClassSessionReports(string academicYear, string semester, DateTime date);
        List<ClassSessionListItem> GetUnplacedSessions(ClassLevel classLevel, Semester semester);
        #endregion

        #region Class Session Records
        void CloseClassSession(int classSessionId, string closedByName);
        ClassSessionRecord? GetCurrentClassSessionRecord(int classSessionId);
        void SaveTeacherRemarks(int classSessionId, string remarks, string submittedByName);
        List<ClassSessionRecord> GetClassSessionRemarkRecords(int classSessionId);
        void DeleteTeacherRemarks(int classSessionRecordId);
        #endregion

        #region Homework
        Homework? GetHomeworkById(int id);
        HomeworkSubmission? SubmitHomework(int homeworkId, Student student, string answer);
        void SaveHomework(int classSessionId, Homework homework);
        bool DeleteHomework(int id);
        HomeworkSubmission? AddHomeworkSubmission(HomeworkSubmission submission);
        List<Homework> GetPastHomework(int classSessionId);
        void UpdateHomeworkAnswer(int submissionId, string answer);
        #endregion

        #region Discussions
        Task<DiscussionThread> AddDiscussionThreadAsync(int classSessionId, FirstPost firstPost);
        Task<Reply> AddReplyAsync(int threadId, int authorId, string comment);
        Task ToggleThreadLikeAsync(int threadId, int personId);
        Task<List<DiscussionThread>> GetThreadsForClassSessionAsync(int classSessionId);
        #endregion

        #region File Attachments
        Task<FileAttachment> UploadFileAsync(IBrowserFile file, string category);
        Task DeleteFileAsync(FileAttachment attachment);
        #endregion

        #region Payments
        Payment AddPayment(Payment payment);
        void UpdatePayment(Payment payment);
        void DeletePayment(int paymentId);
        Payment PrepareNewPayment(SchoolFees schoolFees);
        SchoolFees? GetSchoolFees(int id);
        Student? GetStudentBySchoolFeesId(int schoolFeesId);
        Dictionary<int, double> GetTotalPaidByStudentForLearningPath(int learningPathId);
        FeeAdjustment AddFeeAdjustment(FeeAdjustment adjustment);
        void DeleteFeeAdjustment(int adjustmentId);
        Dictionary<int, int> GetEnrolledStudentCountsForPeriod(int academicPeriodId);
        int GetEnrolledStudentCount(int learningPathId);
        #endregion

        #region Grading
        void SaveCourseGradingConfiguration(CourseGradingConfiguration configuration);
        CourseGradingConfiguration? GetCourseGradingConfiguration(int learningPathId, string courseName);
        List<CourseGradingConfiguration> GetAllCourseGradingConfigurations(int learningPathId);
        List<string> GetCoursesWithoutGradingConfiguration(int learningPathId);
        List<LearningPath> GetSubmittedLearningPaths(string academicYear, string semester);
        void UpdateTestGradeScore(int testGradeId, double score);
        void AddTestGrade(int studentId, string course, double score, GradeType gradeType, int teacherId, string teacherRemark, int learningPathId, DateTime? date = null);
        Dictionary<(string Course, GradeType GradeType), int> GetGradeCountsByLearningPath(int learningPathId);
        Task<TestGrade> AddHomeworkSubmissionGradeAsync(int studentId, string course, double score, int? teacherId, string teacherRemark, int learningPathId, DateTime? date = null, int? submissionId = null);
        void SaveFinalizedGrades(LearningPath learningPath);
        Dictionary<Semester, double> GetStudentAllSemesterGrades(int studentId, EducationLevel educationLevel, ClassLevel classLevel);
        bool AreLearningPathGradesFinalized(int learningPathId);
        #endregion

        #region Curriculum
        List<ClassSession> GetCurriculumSessions(ClassLevel classLevel, Semester semester);
        #endregion

        #region Attendance
        DailyAttendanceLogEntry SaveAttendance(int learningPathId, List<int> presentStudentIds, int teacherId, DateTime? attendanceDate = null);
        public LearningPath? GetLearningPathForAttendance(int id);
        bool HasAttendanceBeenTaken(int learningPathId, DateTime date);
        DailyAttendanceLogEntry? GetAttendanceForDate(int learningPathId, DateTime date);
        int GetNumberOfAttendanceDaysRecorded(int learningPathId);
        double GetDailyAttendanceAverage(int learningPathId, DateTime date);
        #endregion

        #region Student Report Cards
        StudentReportCard? GetStudentReportCard(int studentId, int learningPathId);
        List<StudentReportCard> GetStudentReportCardsForLearningPath(int learningPathId);
        StudentReportCard SaveStudentReportCard(StudentReportCard reportCard);
        void UpdateStudentReportCardRemarks(int studentId, int learningPathId, string? teacherRemarks = null, string? principalRemarks = null);
        #endregion

        #region Archives
        void ArchiveStudent(Student student);
        List<Student> GetArchivedStudents();
        List<string> GetArchivedPaymentsAcademicYears();
        void ArchiveStudentPayments(LearningPath learningPath);
        List<ArchivedStudentPayment> GetArchivedStudentPayments(string academicYear, EducationLevel educationLevel, ClassLevel classLevel, Semester semester);
        List<ArchivedPaymentDetail> GetArchivedPaymentDetails(int archivedStudentPaymentId);
        void ArchiveStudentAttendance(LearningPath learningPath);
        List<AttendanceArchive> GetArchivedStudentAttendance(string academicYear, EducationLevel educationLevel, ClassLevel classLevel, Semester semester);
        List<AttendanceArchive> GetArchivedStudentAttendanceDetails(int studentId, int learningPathId);
        List<string> GetArchivedAttendanceAcademicYears();
        List<DailyAttendanceLogEntry> GetDailyAttendanceForLearningPath(int learningPathId);
        List<string> GetGradeArchiveAcademicYears();
        ArchivedLearningPathGrade? GetArchivedLearningPathGrade(string academicYear, EducationLevel educationLevel, ClassLevel classLevel, Semester semester);
        void ArchiveStudentReportCard(StudentReportCard reportCard);
        void ArchiveLearningPathGrades(LearningPath learningPath);
        List<ArchivedStudentGrade> GetStudentArchivedGrades(int studentId);
        List<ArchivedLearningPathGrade> GetArchivedLearningPathsForStudent(int studentId);
        List<string> GetArchivedLearningPathAcademicYears();
        List<ArchivedLearningPathPayment> GetArchivedLearningPathPayments(string academicYear, Semester semester);
        ArchivedSchoolPaymentSummary? GetArchivedSchoolPaymentSummary(string academicYear, Semester semester);
        void ArchiveSchoolPayments();
        bool IsTermClosing();
        void ArchiveLearningPathPayments(LearningPath lp);
        #endregion

        #region Announcements
        List<Announcement> GetAllAnnouncements();
        List<Announcement> GetActiveAnnouncements();
        Announcement CreateAnnouncement(Announcement announcement);
        Announcement UpdateAnnouncement(Announcement announcement);
        void DeleteAnnouncement(int announcementId);
        #endregion

        #region Quotes
        List<Quote> GetAllQuotes();
        Quote CreateQuote(Quote quote);
        Quote UpdateQuote(Quote quote);
        void DeleteQuote(int quoteId);
        #endregion

        #region Academic Period Management
        string? GetAcademicTermError(int academicYearStartYear, Semester semester);
        AcademicPeriod? GetCurrentAcademicPeriod();
        void SetSchoolAcademicPeriod(AcademicPeriod academicPeriod);
        AcademicPeriod? GetAcademicPeriodByYearAndSemester(int academicYearStartYear, Semester semester);
        List<AcademicPeriod> GetAllAcademicPeriods();
        (int Lessons, int Classes, int Flagged) GetLessonMovesForPeriodChange(AcademicPeriod academicPeriod);
        #endregion

        #region Public Holidays
        List<PublicHoliday> GetPublicHolidaysFrom(DateTime from);
        void AddPublicHoliday(PublicHoliday holiday);
        void UpdatePublicHoliday(PublicHoliday holiday);
        void ConfirmPublicHoliday(int holidayId);
        void DeletePublicHoliday(int holidayId);
        #endregion

        #region Account Management
        void ActivatePerson(Person person);
        void DeactivatePerson(Person person);
        #endregion

        #region Dashboard
        ScheduleEntry? GetLatestEventOrMeetingForDate(DateTime date);
        List<ClassSchedule> GetTodayClassSessionsForStudent(int studentId, int maxCount);
        List<PendingHomeworkItem> GetPendingHomeworkForStudent(int studentId, int maxCount);
        List<(string Course, GradeType GradeType, double Score, int SortKey)> GetRecentGradesForStudent(int studentId, int maxCount);
        List<(string LearningPathName, DateTime Timestamp)> GetTodayAttendanceReports(int maxCount);
        List<(string Course, string ClassLevelName, DateTime Timestamp)> GetTodayTeacherRemarks(int maxCount);
        List<(string ClassLevelName, string AcademicYear, string Term, DateTime DateSubmitted)> GetRecentlySubmittedLearningPaths(int maxCount);
        int GetStaffCount();
        int GetStudentCount();
        int GetGuardianCount();
        int GetActiveClassCount();
        List<ClassSchedule> GetTodayClassSessionsForTeacher(int teacherId, int maxCount);
        List<TeacherSubmissionItem> GetRecentHomeworkSubmissionsForTeacher(int teacherId, int maxCount);
        #endregion

        #region Pagination and Filtering
        IQueryable<StudentListItem> GetStudentsForList();
        IQueryable<StaffListItem> GetStaffForList();
        IQueryable<GuardianListItem> GetGuardiansForList();
        IQueryable<LearningPathListItem> GetLearningPathsForList();
        List<LearningPathListItem> GetEnrollableLearningPaths(EducationLevel educationLevel, ClassLevel classLevel);
        #endregion
    }
}