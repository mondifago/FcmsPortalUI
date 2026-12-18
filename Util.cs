using FcmsPortal;
using FcmsPortal.Constants;
using FcmsPortal.Enums;
using FcmsPortal.Models;
using FcmsPortalUI.DTOs;
using Microsoft.AspNetCore.Components.Forms;
using System.Globalization;
using System.Net;
using System.Text.RegularExpressions;

namespace FcmsPortalUI
{
    public static class Util
    {
        public static string GetFullName(Person person)
        {
            if (person == null) return "-";

            string middleName = string.IsNullOrEmpty(person.MiddleName) ? "" : $" {person.MiddleName}";
            return $"{person.FirstName}{middleName} {person.LastName}";
        }

        public static string GetFormattedAddress(Address address)
        {
            if (address == null)
                return string.Empty;

            var parts = new[] { address.Street, address.City, address.State, address.PostalCode, address.Country };
            return string.Join(", ", parts.Where(p => !string.IsNullOrWhiteSpace(p)));
        }
        public static string GetLearningPathName(LearningPath learningPath)
        {
            if (learningPath == null) return "-";
            return $"{learningPath.EducationLevel.ToDisplayName()} - {learningPath.ClassLevel.ToDisplayName()} ({learningPath.AcademicYear} {learningPath.Semester.ToTermDisplay()})";
        }

        public static string GetApprovalStatusBadgeClass(PrincipalApprovalStatus status)
        {
            return status switch
            {
                PrincipalApprovalStatus.Approved => "badge bg-success",
                PrincipalApprovalStatus.Review => "badge bg-info",
                PrincipalApprovalStatus.Pending => "badge bg-warning",
                _ => "badge bg-secondary"
            };
        }

        public static string GetReportCardButtonClass(string? teacherRemark, string? principalRemark)
        {
            bool hasTeacherRemark = !string.IsNullOrWhiteSpace(teacherRemark);
            bool hasPrincipalRemark = !string.IsNullOrWhiteSpace(principalRemark);

            if (hasTeacherRemark && hasPrincipalRemark)
                return "btn btn-sm btn-success me-1";

            if (hasTeacherRemark || hasPrincipalRemark)
                return "btn btn-sm btn-warning me-1";

            return "btn btn-sm btn-info me-1";
        }

        public static string GetInitials(Person person)
        {
            string initials = "";

            if (!string.IsNullOrEmpty(person.FirstName) && person.FirstName.Length > 0)
                initials += person.FirstName[0];

            if (!string.IsNullOrEmpty(person.LastName) && person.LastName.Length > 0)
                initials += person.LastName[0];

            return initials;
        }

        public static void ToggleItemSelection<T>(int itemId, object isChecked, HashSet<int> selectedIds)
        {
            if (isChecked is bool checkedValue)
            {
                if (checkedValue && !selectedIds.Contains(itemId))
                {
                    selectedIds.Add(itemId);
                }
                else if (!checkedValue && selectedIds.Contains(itemId))
                {
                    selectedIds.Remove(itemId);
                }
            }
        }

        public static string FormatTextWithLinks(string content)
        {
            if (string.IsNullOrEmpty(content))
                return "";

            string formatted = WebUtility.HtmlEncode(content).Replace(Environment.NewLine, "<br>").Replace("\n", "<br>");

            string urlPattern = @"(https?:\/\/(?:www\.|(?!www))[a-zA-Z0-9][a-zA-Z0-9-]+[a-zA-Z0-9]\.[^\s]{2,}|www\.[a-zA-Z0-9][a-zA-Z0-9-]+[a-zA-Z0-9]\.[^\s]{2,}|https?:\/\/(?:www\.|(?!www))[a-zA-Z0-9]+\.[^\s]{2,}|www\.[a-zA-Z0-9]+\.[^\s]{2,})";
            formatted = Regex.Replace(
                formatted,
                urlPattern,
                match =>
                {
                    string url = match.Value;
                    if (!url.StartsWith("http://") && !url.StartsWith("https://"))
                        url = "https://" + url;
                    return $"<a href=\"{url}\" target=\"_blank\">{match.Value}</a>";
                }
            );

            return formatted;
        }

        public static string FormatFileSize(long bytes)
        {
            string[] suffixes = { "B", "KB", "MB", "GB" };
            int i = 0;
            double size = bytes;

            while (size >= FcmsConstants.BYTES_IN_KILOBYTE && i < suffixes.Length - 1)
            {
                size /= FcmsConstants.BYTES_IN_KILOBYTE;
                i++;
            }
            return $"{size:F2} {suffixes[i]}";
        }

        public static string GetFileIcon(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
                return "fa fa-file";

            string ext = System.IO.Path.GetExtension(fileName).ToLowerInvariant();

            return ext switch
            {
                ".pdf" => "fa fa-file-pdf",
                ".doc" or ".docx" => "fa fa-file-word",
                ".xls" or ".xlsx" => "fa fa-file-excel",
                ".ppt" or ".pptx" => "fa fa-file-powerpoint",
                ".jpg" or ".jpeg" or ".png" or ".gif" => "fa fa-file-image",
                ".zip" or ".rar" => "fa fa-file-archive",
                ".txt" => "fa fa-file-alt",
                _ => "fa fa-file"
            };
        }

        public static bool IsPdfFile(string fileName)
        {
            return System.IO.Path.GetExtension(fileName).ToLowerInvariant() == ".pdf";
        }

        public static bool IsImageFile(string fileName)
        {
            return System.IO.Path.GetExtension(fileName).ToLowerInvariant() is ".jpg" or ".jpeg" or ".png" or ".gif";
        }

        public static string FormatCount(int count, string singular, string plural)
        {
            return count == 1 ? $"1 {singular}" : $"{count} {plural}";
        }

        public static string GetScheduleTitle(ScheduleEntry schedule)
        {
            if (!string.IsNullOrEmpty(schedule.Title))
                return schedule.Title;
            if (!string.IsNullOrEmpty(schedule.Meeting))
                return schedule.Meeting;
            if (!string.IsNullOrEmpty(schedule.Event))
                return schedule.Event;
            return "Untitled Schedule";
        }

        public static string GetScheduleTypeColor(ScheduleEntry schedule)
        {
            if (!string.IsNullOrEmpty(schedule.Meeting))
                return "bg-warning";
            if (!string.IsNullOrEmpty(schedule.Event))
                return "bg-success";
            return "bg-primary";
        }

        public static string GetClassScheduleColor(ClassScheduleListItem classSchedule)
        {
            if (classSchedule.DateIssues.Any())
                return "bg-danger";
            if (classSchedule.ClassSessionId == null)
                return "bg-secondary";
            return "bg-info";
        }

        public static string GetScheduleTypeIcon(ScheduleEntry schedule)
        {
            if (!string.IsNullOrEmpty(schedule.Meeting))
                return "users";
            if (!string.IsNullOrEmpty(schedule.Event))
                return "calendar-day";
            return "calendar";
        }

        public static string GetScheduleTypeDisplayName(ScheduleEntry schedule)
        {
            if (!string.IsNullOrEmpty(schedule.Meeting))
                return "Meeting";
            if (!string.IsNullOrEmpty(schedule.Event))
                return "Event";
            return "Schedule";
        }

        public static string GetSessionStateBadgeClass(SessionState state)
        {
            if (state == SessionState.Completed)
                return "badge bg-success";

            if (state == SessionState.InProgress)
                return "badge bg-primary";

            return "badge bg-danger";
        }

        public static string GetPublicHolidayStatusBadgeClass(PublicHolidayStatus status)
        {
            if (status == PublicHolidayStatus.Estimated)
                return "badge bg-warning text-dark";
            if (status == PublicHolidayStatus.Added)
                return "badge bg-info";
            return "badge bg-success";
        }

        public static string GetPublicHolidayDatesText(PublicHoliday holiday)
        {
            if (holiday.StartDate.Date == holiday.EndDate.Date)
                return holiday.StartDate.ToString("ddd, MMM dd, yyyy");
            if (holiday.StartDate.Year != holiday.EndDate.Year)
                return $"{holiday.StartDate:ddd, MMM dd, yyyy} – {holiday.EndDate:ddd, MMM dd, yyyy}";
            return $"{holiday.StartDate:ddd, MMM dd} – {holiday.EndDate:ddd, MMM dd, yyyy}";
        }

        public static string GetPromotionStatusForArchive(LearningPath learningPath, bool isPromoted)
        {
            if (!isPromoted)
                return "NOT PROMOTED";

            if (LogicMethods.IsLastClassInEducationLevel(learningPath.EducationLevel, learningPath.ClassLevel))
                return "GRADUATED";

            var (nextEducation, nextClass) = LogicMethods.GetNextEducationLevelAndClass(
                learningPath.EducationLevel, learningPath.ClassLevel);

            if (nextEducation.HasValue && nextEducation != learningPath.EducationLevel)
            {
                return $"PROMOTED to {nextEducation.Value.ToDisplayName()} {nextClass.Value.ToDisplayName()}";
            }

            var nextClassLevel = LogicMethods.GetNextClassLevel(learningPath.EducationLevel, learningPath.ClassLevel);
            return $"PROMOTED to {learningPath.EducationLevel.ToDisplayName()} {nextClassLevel.Value.ToDisplayName()}";
        }

        public static string GetGradeCode(double totalGrade)
        {
            return LogicMethods.GetGradeCode(totalGrade);
        }

        public static string GetGradeRemark(double grade)
        {
            if (grade >= FcmsConstants.EXCELLENT_GRADE_MIN) return "Excellent";
            if (grade >= FcmsConstants.VERY_GOOD_GRADE_MIN) return "Very Good";
            if (grade >= FcmsConstants.GOOD_GRADE_MIN) return "Good";
            if (grade >= FcmsConstants.AVERAGE_GRADE_MIN) return "Average";
            if (grade >= FcmsConstants.FAIR_GRADE_MIN) return "Fair";
            return "Needs Improvement";
        }

        public static string GetGradeColorClass(double grade, bool useTextPrefix = false)
        {
            string prefix = useTextPrefix ? "text-" : "";

            if (grade >= FcmsConstants.A_GRADE_MIN) return $"{prefix}success";
            if (grade >= FcmsConstants.B_GRADE_MIN) return $"{prefix}warning";
            return $"{prefix}danger";
        }

        public static string GetOrdinalNumber(int number)
        {
            if (number <= 0) return number.ToString();

            if (number % 100 >= 11 && number % 100 <= 13)
                return $"{number}th";

            return (number % 10) switch
            {
                FcmsConstants.FIRST_PLACE => $"{number}st",
                FcmsConstants.SECOND_PLACE => $"{number}nd",
                FcmsConstants.THIRD_PLACE => $"{number}rd",
                _ => $"{number}th"
            };
        }

        public static string GetRankColorClass(int rank)
        {
            return rank switch
            {
                FcmsConstants.FIRST_PLACE => "text-warning",
                FcmsConstants.SECOND_PLACE => "text-secondary",
                FcmsConstants.THIRD_PLACE => "text-danger",
                _ => "text-muted"
            };
        }

        public static string GetGradeTypeName(GradeType gradeType)
        {
            return gradeType switch
            {
                GradeType.Homework => "HW",
                GradeType.Quiz => "Quiz",
                GradeType.Exam => "Exam",
                _ => gradeType.ToString()
            };
        }

        public static string GetPromotionButtonText(EducationLevel educationLevel, ClassLevel classLevel)
        {
            if (LogicMethods.IsLastClassInEducationLevel(educationLevel, classLevel))
            {
                return "Graduate";
            }
            return "Promote";
        }

        public static bool IsValidImageFile(IBrowserFile file)
        {
            var allowedTypes = new[] { "image/jpeg", "image/jpg", "image/png", "image/gif", "image/webp" };
            return allowedTypes.Contains(file.ContentType.ToLower());
        }

        public static string GetLogoDisplayUrl(string logoUrl)
        {
            if (string.IsNullOrEmpty(logoUrl))
                return "";

            if (logoUrl.StartsWith("data:image"))
                return logoUrl;

            return logoUrl;
        }

        public static async Task<IBrowserFile> ResizeImageForLogo(IBrowserFile originalFile)
        {
            return await originalFile.RequestImageFileAsync("image/jpeg", 400, 400);
        }

        public static bool IsStudentEnrolled(Student student)
        {
            return student?.LearningPathId > 0;
        }

        public static string ToTermDisplay(this Semester semester)
        {
            return semester switch
            {
                Semester.First => "First Term",
                Semester.Second => "Second Term",
                Semester.Third => "Third Term",
                _ => semester.ToString()
            };
        }

        public static string ToTermDisplay(this string semesterString)
        {
            if (string.IsNullOrEmpty(semesterString))
                return string.Empty;

            if (Enum.TryParse<Semester>(semesterString, out var semester))
            {
                return semester.ToTermDisplay();
            }
            return semesterString;
        }

        public static string ToDisplayName(this ClassLevel classLevel)
        {
            return classLevel switch
            {
                ClassLevel.KG_Daycare => "Day Care",
                ClassLevel.KG_PlayGroup => "Play Group",
                ClassLevel.KG_PreNursery => "Pre-Nursery",
                ClassLevel.KG_Nursery => "Nursery",
                ClassLevel.PRI_1 => "Primary 1",
                ClassLevel.PRI_2 => "Primary 2",
                ClassLevel.PRI_3 => "Primary 3",
                ClassLevel.PRI_4 => "Primary 4",
                ClassLevel.PRI_5 => "Primary 5",
                ClassLevel.PRI_6 => "Primary 6",
                ClassLevel.JC_1 => "JSS 1",
                ClassLevel.JC_2 => "JSS 2",
                ClassLevel.JC_3 => "JSS 3",
                ClassLevel.SC_1 => "SSS 1",
                ClassLevel.SC_2 => "SSS 2",
                ClassLevel.SC_3 => "SSS 3",
                ClassLevel.None => "",
                _ => classLevel.ToString()
            };
        }

        public static string ToDisplayName(this EducationLevel educationLevel)
        {
            return educationLevel switch
            {
                EducationLevel.Kindergarten => "Kindergarten",
                EducationLevel.Primary => "Primary School",
                EducationLevel.JuniorCollege => "Junior College",
                EducationLevel.SeniorCollege => "Senior College",
                EducationLevel.None => "",
                _ => educationLevel.ToString()
            };
        }

        public static string ToDisplayName(this ScheduleDateIssue issue)
        {
            return issue switch
            {
                ScheduleDateIssue.Weekend => "Weekend",
                ScheduleDateIssue.BeforeTermStart => "Before term starts",
                ScheduleDateIssue.AfterTermEnd => "After term ends",
                ScheduleDateIssue.DuringExams => "During exams",
                ScheduleDateIssue.InMidTermBreak => "Mid-term break",
                ScheduleDateIssue.PublicHoliday => "Public holiday",
                _ => issue.ToString()
            };
        }

        public static string GetDateIssuesText(List<ScheduleDateIssue> issues)
        {
            return string.Join(" · ", issues.Select(issue => issue.ToDisplayName()));
        }

        public static string GetClassSessionCode(ClassLevel classLevel, Semester semester, string course, int sessionNumber)
        {
            return $"{classLevel.ToCode()}-T{(int)semester}-{GetCourseCode(course)}-{sessionNumber:D3}";
        }

        public static ClassSessionListItem ToClassSessionListItem(this ClassScheduleListItem schedule)
        {
            return new ClassSessionListItem
            {
                Id = schedule.ClassSessionId.GetValueOrDefault(),
                SessionNumber = schedule.SessionNumber,
                Course = schedule.Course,
                Topic = schedule.Topic,
                Description = schedule.Description,
                TeacherName = schedule.TeacherName,
                ScheduledAt = schedule.DateTime,
                ScheduledEnd = schedule.DateTime.Add(schedule.Duration),
                ClosedAt = schedule.ClosedAt
            };
        }

        public static string ToCode(this ClassLevel classLevel)
        {
            return classLevel switch
            {
                ClassLevel.KG_Daycare => "DYC",
                ClassLevel.KG_PlayGroup => "PLG",
                ClassLevel.KG_PreNursery => "PNS",
                ClassLevel.KG_Nursery => "NUR",
                ClassLevel.PRI_1 => "PRI1",
                ClassLevel.PRI_2 => "PRI2",
                ClassLevel.PRI_3 => "PRI3",
                ClassLevel.PRI_4 => "PRI4",
                ClassLevel.PRI_5 => "PRI5",
                ClassLevel.PRI_6 => "PRI6",
                ClassLevel.JC_1 => "JSS1",
                ClassLevel.JC_2 => "JSS2",
                ClassLevel.JC_3 => "JSS3",
                ClassLevel.SC_1 => "SSS1",
                ClassLevel.SC_2 => "SSS2",
                ClassLevel.SC_3 => "SSS3",
                ClassLevel.None => "",
                _ => classLevel.ToString().Replace("_", "")
            };
        }

        public static string GetCourseCode(string course)
        {
            var letters = new string(course.Where(char.IsLetter).ToArray());

            if (letters.Length == 0)
                return "GEN";

            return letters.Substring(0, Math.Min(3, letters.Length)).ToUpperInvariant();
        }

        public static string? GetYouTubeEmbedUrl(string? url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return null;

            string? videoId = null;

            if (url.Contains("youtu.be/"))
            {
                var uri = new Uri(url);
                videoId = uri.AbsolutePath.TrimStart('/').Split('?')[0];
            }

            if (url.Contains("youtube.com/watch"))
            {
                var uri = new Uri(url);
                var query = System.Web.HttpUtility.ParseQueryString(uri.Query);
                videoId = query["v"];
            }

            if (url.Contains("youtube.com/embed/"))
            {
                var uri = new Uri(url);
                videoId = uri.AbsolutePath.Replace("/embed/", "").Split('?')[0];
            }

            if (string.IsNullOrEmpty(videoId))
                return null;

            return $"https://www.youtube.com/embed/{videoId}";
        }

        public static bool IsValidYouTubeUrl(string? url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return false;

            return url.Contains("youtube.com/watch") ||
                   url.Contains("youtu.be/") ||
                   url.Contains("youtube.com/embed/");
        }

        public static ValidationMessageStore CreateFieldAwareMessageStore(EditContext editContext)
        {
            var messageStore = new ValidationMessageStore(editContext);

            editContext.OnFieldChanged += (_, args) =>
            {
                messageStore.Clear(args.FieldIdentifier);
                editContext.NotifyValidationStateChanged();
            };

            return messageStore;
        }

        public static string Money(double amount)
        {
            return amount.ToString("C", new CultureInfo("en-NG"));
        }

        public static string FormatTimeAgo(DateTime timestamp, DateTime now)
        {
            var elapsed = now - timestamp;

            if (elapsed < TimeSpan.FromMinutes(1))
                return "just now";

            if (elapsed < TimeSpan.FromHours(1))
                return $"{(int)elapsed.TotalMinutes} min ago";

            if (elapsed < TimeSpan.FromDays(1))
                return FormatUnitAgo((int)elapsed.TotalHours, "hour");

            var days = (int)elapsed.TotalDays;

            if (days < FcmsConstants.DAYS_IN_WEEK)
                return FormatUnitAgo(days, "day");

            if (days < FcmsConstants.DAYS_IN_MONTH)
                return FormatUnitAgo(days / FcmsConstants.DAYS_IN_WEEK, "week");

            if (days < FcmsConstants.DAYS_IN_YEAR)
                return FormatUnitAgo(days / FcmsConstants.DAYS_IN_MONTH, "month");

            return FormatUnitAgo(days / FcmsConstants.DAYS_IN_YEAR, "year");
        }

        private static string FormatUnitAgo(int value, string unit)
        {
            return value == 1 ? $"1 {unit} ago" : $"{value} {unit}s ago";
        }
    }
}
