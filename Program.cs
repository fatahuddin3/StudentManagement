// School Management System - C#
// All console input is collected in Program.Main and passed as arguments.
// Requires .NET 6.0 or later.
using System;
using System.Collections.Generic;
using System.Linq;

class SchoolManagementSystem
{
    private readonly Dictionary<int, Dictionary<string, string>> students = new();
    private readonly Dictionary<int, Dictionary<string, string>> teachers = new();
    private readonly Dictionary<int, Dictionary<string, string>> courses = new();
    private readonly Dictionary<int, Dictionary<string, string>> books = new();
    private readonly Dictionary<int, Dictionary<string, string>> notices = new();
    private readonly SortedDictionary<int, string> studentDirectory = new();
    private readonly Dictionary<int, SortedDictionary<string, string>> attendance = new();
    private readonly Dictionary<int, SortedDictionary<int, double>> marks = new();
    private readonly Dictionary<int, double> feesDue = new();
    private readonly SortedSet<string> subjects = new();
    private readonly Dictionary<int, HashSet<int>> enrollments = new();
    private readonly Queue<int> admissionQueue = new();
    private readonly Dictionary<int, Dictionary<string, string>> pendingAdmissions = new();
    private readonly PriorityQueue<int, (int, int)> urgentTasks = new();
    private readonly Dictionary<int, Dictionary<string, string>> taskDetails = new();
    private readonly Stack<int> deletedStudents = new();
    private readonly Dictionary<int, Dictionary<string, string>> deletedStudentData = new();
    private int nextTaskId = 1;

    private bool StudentExists(int id) => students.ContainsKey(id);
    private bool TeacherExists(int id) => teachers.ContainsKey(id);
    private bool CourseExists(int id) => courses.ContainsKey(id);

    private void PrintStudent(int id)
    {
        var s = students[id];
        Console.WriteLine($"{id,-8}{s["name"],-24}{s["class"],-14}{s["phone"]}");
    }
    private double Average(int id)
    {
        if (!marks.TryGetValue(id, out var scores) || scores.Count == 0) return 0;
        return scores.Values.Average();
    }
    private static string Grade(double m)
    {
        if (m >= 80) return "A+";
        if (m >= 70) return "A";
        if (m >= 60) return "A-";
        if (m >= 50) return "B";
        if (m >= 40) return "C";
        if (m >= 33) return "D";
        return "F";
    }

    // STUDENTS
    public void AddStudent(int id, string name, string cls, string phone)
    {
        if (students.ContainsKey(id)) { Console.WriteLine("ID already exists."); return; }
        students[id] = new() { ["name"] = name, ["class"] = cls, ["phone"] = phone };
        studentDirectory[id] = name; feesDue[id] = 0;
        Console.WriteLine("Student added.");
    }
    public void UpdateStudent(int id, string name, string cls, string phone)
    {
        if (!StudentExists(id)) { Console.WriteLine("Student not found."); return; }
        var s = students[id];
        s["name"] = name; s["class"] = cls; s["phone"] = phone;
        studentDirectory[id] = name;
        Console.WriteLine("Student updated.");
    }
    public void DeleteStudent(int id)
    {
        if (!StudentExists(id)) { Console.WriteLine("Student not found."); return; }
        deletedStudentData[id] = new(students[id]); deletedStudents.Push(id);
        students.Remove(id); studentDirectory.Remove(id); attendance.Remove(id);
        marks.Remove(id); feesDue.Remove(id); enrollments.Remove(id);
        foreach (var book in books.Values)
            if (book["borrowedBy"] == id.ToString())
            { book["borrowedBy"] = "-1"; book["available"] = "1"; }
        Console.WriteLine("Student deleted. Basic record can be restored with Undo.");
    }
    public void UndoDelete()
    {
        if (deletedStudents.Count == 0) { Console.WriteLine("Nothing to undo."); return; }
        int id = deletedStudents.Pop();
        if (students.ContainsKey(id))
        { Console.WriteLine("ID is already in use."); deletedStudentData.Remove(id); return; }
        students[id] = deletedStudentData[id];
        studentDirectory[id] = students[id]["name"]; feesDue[id] = 0;
        deletedStudentData.Remove(id);
        Console.WriteLine("Basic student record restored. Related records are not restored.");
    }
    public void SearchStudent(int id)
    {
        if (!StudentExists(id)) { Console.WriteLine("Student not found."); return; }
        Console.WriteLine($"{"ID",-8}{"Name",-24}{"Class",-14}Phone");
        PrintStudent(id);
    }
    public void ListStudents()
    {
        if (studentDirectory.Count == 0) { Console.WriteLine("No students."); return; }
        Console.WriteLine($"{"ID",-8}{"Name",-24}{"Class",-14}Phone");
        foreach (int id in studentDirectory.Keys)
            if (students.ContainsKey(id)) PrintStudent(id);
    }

    // TEACHERS
    public void AddTeacher(int id, string name, string subject, string phone)
    {
        if (teachers.ContainsKey(id)) { Console.WriteLine("ID already exists."); return; }
        teachers[id] = new() { ["name"] = name, ["subject"] = subject, ["phone"] = phone };
        subjects.Add(subject); Console.WriteLine("Teacher added.");
    }
    public void ListTeachers()
    {
        if (teachers.Count == 0) { Console.WriteLine("No teachers."); return; }
        foreach (var x in teachers)
            Console.WriteLine($"{x.Key} | {x.Value["name"]} | {x.Value["subject"]} | {x.Value["phone"]}");
    }

    // COURSES AND ENROLLMENT
    public void AddCourse(int id, string name, int teacherId)
    {
        if (courses.ContainsKey(id)) { Console.WriteLine("Course ID exists."); return; }
        if (teacherId != 0 && !TeacherExists(teacherId))
        { Console.WriteLine("Teacher not found."); return; }
        courses[id] = new() { ["name"] = name, ["teacherId"] = teacherId.ToString() };
        subjects.Add(name); Console.WriteLine("Course added.");
    }
    public void ListCourses()
    {
        if (courses.Count == 0) { Console.WriteLine("No courses."); return; }
        foreach (var x in courses)
        {
            int tid = int.Parse(x.Value["teacherId"]);
            string teacher = tid == 0 ? "No teacher assigned" :
                teachers.ContainsKey(tid) ? teachers[tid]["name"] : "Unknown teacher";
            Console.WriteLine($"{x.Key} | {x.Value["name"]} | {teacher}");
        }
    }
    public void ListSubjects()
    {
        if (subjects.Count == 0) Console.WriteLine("No subjects.");
        foreach (string subject in subjects) Console.WriteLine(subject);
    }
    public void EnrollStudent(int studentId, int courseId)
    {
        if (!StudentExists(studentId) || !CourseExists(courseId))
        { Console.WriteLine("Invalid student/course."); return; }
        if (!enrollments.ContainsKey(studentId)) enrollments[studentId] = new();
        if (!enrollments[studentId].Add(courseId)) Console.WriteLine("Already enrolled.");
        else Console.WriteLine("Enrollment successful.");
    }
    public void ShowCoursesForStudent(int id)
    {
        if (!StudentExists(id)) { Console.WriteLine("Student not found."); return; }
        if (!enrollments.TryGetValue(id, out var set) || set.Count == 0)
        { Console.WriteLine("No enrollments."); return; }
        foreach (int cid in set)
            if (courses.ContainsKey(cid)) Console.WriteLine($"{cid} - {courses[cid]["name"]}");
    }

    // ATTENDANCE
    public void RecordAttendance(int id, string date, string status)
    {
        if (!StudentExists(id)) { Console.WriteLine("Student not found."); return; }
        status = status.ToUpperInvariant();
        if (status != "Y" && status != "N") { Console.WriteLine("Enter Y or N."); return; }
        if (!attendance.ContainsKey(id)) attendance[id] = new();
        attendance[id][date] = status == "Y" ? "Present" : "Absent";
        Console.WriteLine("Attendance saved.");
    }
    public void AttendanceReport(int id)
    {
        if (!StudentExists(id)) { Console.WriteLine("Student not found."); return; }
        if (!attendance.TryGetValue(id, out var records) || records.Count == 0)
        { Console.WriteLine("No attendance."); return; }
        int p = 0, a = 0;
        foreach (var x in records)
        {
            Console.WriteLine($"{x.Key} : {x.Value}");
            if (x.Value == "Present") p++; else a++;
        }
        Console.WriteLine($"Present: {p}, Absent: {a}, Percentage: {(100.0 * p / (p + a)):F2}%");
    }

    // MARKS
    public void AddMarks(int studentId, int courseId, double score)
    {
        if (!StudentExists(studentId) || !CourseExists(courseId))
        { Console.WriteLine("Invalid student/course."); return; }
        if (!enrollments.TryGetValue(studentId, out var set) || !set.Contains(courseId))
        { Console.WriteLine("Enroll student first."); return; }
        if (score < 0 || score > 100 || double.IsNaN(score))
        { Console.WriteLine("Invalid marks."); return; }
        if (!marks.ContainsKey(studentId)) marks[studentId] = new();
        marks[studentId][courseId] = score;
        Console.WriteLine("Marks saved.");
    }
    public void ShowResult(int id)
    {
        if (!StudentExists(id)) { Console.WriteLine("Student not found."); return; }
        if (!marks.TryGetValue(id, out var scores) || scores.Count == 0)
        { Console.WriteLine("No marks."); return; }
        Console.WriteLine($"Results for {students[id]["name"]}");
        foreach (var x in scores)
        {
            string name = courses.ContainsKey(x.Key) ? courses[x.Key]["name"] : "Unknown";
            Console.WriteLine($"{name} : {x.Value} Grade: {Grade(x.Value)}");
        }
        double avg = Average(id);
        Console.WriteLine($"Average: {avg:F2} Overall grade: {Grade(avg)}");
    }

    // FEES
    public void AddFee(int id, double amount)
    {
        if (!StudentExists(id)) { Console.WriteLine("Student not found."); return; }
        if (amount <= 0 || double.IsNaN(amount))
        { Console.WriteLine("Amount must be positive."); return; }
        feesDue[id] += amount; Console.WriteLine($"New due: {feesDue[id]}");
    }
    public void PayFee(int id, double amount)
    {
        if (!StudentExists(id)) { Console.WriteLine("Student not found."); return; }
        if (amount <= 0 || amount > feesDue[id] || double.IsNaN(amount))
        { Console.WriteLine($"Invalid amount. Due: {feesDue[id]}"); return; }
        feesDue[id] -= amount; Console.WriteLine($"Remaining due: {feesDue[id]}");
    }
    public void UnpaidFees()
    {
        bool found = false;
        foreach (var x in feesDue)
            if (x.Value > 0 && students.ContainsKey(x.Key))
            { found = true; Console.WriteLine($"{x.Key} {students[x.Key]["name"]} due: {x.Value}"); }
        if (!found) Console.WriteLine("No outstanding fees.");
    }

    // LIBRARY
    public void AddBook(int id, string title, string author)
    {
        if (books.ContainsKey(id)) { Console.WriteLine("Book ID exists."); return; }
        books[id] = new() { ["title"] = title, ["author"] = author, ["available"] = "1", ["borrowedBy"] = "-1" };
        Console.WriteLine("Book added.");
    }
    public void ListBooks()
    {
        if (books.Count == 0) { Console.WriteLine("No books."); return; }
        foreach (var x in books)
            Console.WriteLine($"{x.Key} | {x.Value["title"]} | {x.Value["author"]} | {(x.Value["available"] == "1" ? "Available" : "Borrowed")}");
    }
    public void BorrowBook(int bookId, int studentId)
    {
        if (!books.ContainsKey(bookId) || !StudentExists(studentId))
        { Console.WriteLine("Invalid book/student."); return; }
        if (books[bookId]["available"] == "0") { Console.WriteLine("Book already borrowed."); return; }
        books[bookId]["available"] = "0"; books[bookId]["borrowedBy"] = studentId.ToString();
        Console.WriteLine("Book borrowed.");
    }
    public void ReturnBook(int id)
    {
        if (!books.ContainsKey(id)) { Console.WriteLine("Book not found."); return; }
        if (books[id]["available"] == "1") { Console.WriteLine("Book is not borrowed."); return; }
        books[id]["available"] = "1"; books[id]["borrowedBy"] = "-1";
        Console.WriteLine("Book returned.");
    }

    // NOTICES
    public void AddNotice(int id, string title, string message)
    {
        if (notices.ContainsKey(id)) { Console.WriteLine("Notice ID exists."); return; }
        notices[id] = new() { ["title"] = title, ["message"] = message };
        Console.WriteLine("Notice published.");
    }
    public void ListNotices()
    {
        if (notices.Count == 0) { Console.WriteLine("No notices."); return; }
        foreach (var x in notices)
            Console.WriteLine($"\nNotice #{x.Key} {x.Value["title"]}\n{x.Value["message"]}");
    }

    // ADMISSIONS
    public void RequestAdmission(int id, string name, string cls, string phone)
    {
        if (students.ContainsKey(id) || pendingAdmissions.ContainsKey(id))
        { Console.WriteLine("ID already registered/pending."); return; }
        pendingAdmissions[id] = new() { ["name"] = name, ["class"] = cls, ["phone"] = phone };
        admissionQueue.Enqueue(id); Console.WriteLine("Admission request queued.");
    }
    public void ProcessAdmission()
    {
        if (admissionQueue.Count == 0) { Console.WriteLine("No pending admissions."); return; }
        int id = admissionQueue.Dequeue();
        if (!pendingAdmissions.ContainsKey(id)) { Console.WriteLine("Request data missing."); return; }
        if (students.ContainsKey(id))
        { pendingAdmissions.Remove(id); Console.WriteLine("ID is already registered."); return; }
        students[id] = pendingAdmissions[id]; studentDirectory[id] = students[id]["name"];
        feesDue[id] = 0; pendingAdmissions.Remove(id);
        Console.WriteLine($"Admission approved for {students[id]["name"]}.");
    }

    // PRIORITY TASKS
    public void AddTask(int priority, string description)
    {
        if (priority < 1 || priority > 5) { Console.WriteLine("Priority must be 1-5."); return; }
        int id = nextTaskId++;
        taskDetails[id] = new() { ["priority"] = priority.ToString(), ["description"] = description };
        urgentTasks.Enqueue(id, (-priority, -id));
        Console.WriteLine("Task added.");
    }
    public void ProcessTask()
    {
        if (urgentTasks.Count == 0) { Console.WriteLine("No tasks."); return; }
        int id = urgentTasks.Dequeue();
        if (!taskDetails.ContainsKey(id)) { Console.WriteLine("Task data missing."); return; }
        var task = taskDetails[id];
        Console.WriteLine($"Processing task #{id} priority {task["priority"]}: {task["description"]}");
        taskDetails.Remove(id);
    }
    public void ListTasks()
    {
        if (urgentTasks.Count == 0) { Console.WriteLine("No tasks."); return; }
        foreach (var item in urgentTasks.UnorderedItems.OrderBy(x => x.Priority))
        {
            int id = item.Element;
            if (taskDetails.ContainsKey(id))
            {
                var task = taskDetails[id];
                Console.WriteLine($"Priority {task["priority"]} | #{id} | {task["description"]}");
            }
        }
    }
    public void Summary()
    {
        Console.WriteLine("\n===== SCHOOL SUMMARY =====");
        Console.WriteLine($"Students: {students.Count}");
        Console.WriteLine($"Teachers: {teachers.Count}");
        Console.WriteLine($"Courses: {courses.Count}");
        Console.WriteLine($"Books: {books.Count}");
        Console.WriteLine($"Notices: {notices.Count}");
        Console.WriteLine($"Admission requests: {admissionQueue.Count}");
        Console.WriteLine($"Admin tasks: {urgentTasks.Count}");
    }
}

class Program
{
    // All ReadLine calls are confined to Main.
    static void Main()
    {
        SchoolManagementSystem school = new SchoolManagementSystem();
        int choice = -1;

        do
        {
            Console.WriteLine("\n===== SCHOOL MANAGEMENT SYSTEM =====");
            Console.WriteLine(" 1 Add student       2 Update student       3 Delete student");
            Console.WriteLine(" 4 Undo delete       5 Search student       6 List students");
            Console.WriteLine(" 7 Add teacher       8 List teachers        9 Add course");
            Console.WriteLine("10 List courses     11 List unique subjects 12 Enroll student");
            Console.WriteLine("13 Student courses  14 Record attendance    15 Attendance report");
            Console.WriteLine("16 Add marks        17 Show result          18 Add fee due");
            Console.WriteLine("19 Pay fee          20 Unpaid fees          21 Add book");
            Console.WriteLine("22 List books       23 Borrow book          24 Return book");
            Console.WriteLine("25 Publish notice   26 List notices         27 Request admission");
            Console.WriteLine("28 Process admission 29 Add urgent task      30 Process urgent task");
            Console.WriteLine("31 List urgent tasks 32 School summary       0 Exit");

            if (!int.TryParse(Console.ReadLine(), out choice))
            {
                Console.WriteLine("Enter a valid menu number.");
                choice = -1;
                continue;
            }

            int id, sid, cid, tid, priority;
            double amount, score;
            string name, cls, phone, subject, date, status, title, author, message, description;

            switch (choice)
            {
                case 1:
                    Console.Write("Student ID: "); id = int.Parse(Console.ReadLine()!);
                    Console.Write("Name: "); name = Console.ReadLine() ?? "";
                    Console.Write("Class: "); cls = Console.ReadLine() ?? "";
                    Console.Write("Phone: "); phone = Console.ReadLine() ?? "";
                    school.AddStudent(id, name, cls, phone); break;

                case 2:
                    Console.Write("Student ID: "); id = int.Parse(Console.ReadLine()!);
                    Console.Write("New name: "); name = Console.ReadLine() ?? "";
                    Console.Write("New class: "); cls = Console.ReadLine() ?? "";
                    Console.Write("New phone: "); phone = Console.ReadLine() ?? "";
                    school.UpdateStudent(id, name, cls, phone); break;

                case 3:
                    Console.Write("Student ID: "); id = int.Parse(Console.ReadLine()!);
                    school.DeleteStudent(id); break;
                case 4: school.UndoDelete(); break;
                case 5:
                    Console.Write("Student ID: "); id = int.Parse(Console.ReadLine()!);
                    school.SearchStudent(id); break;
                case 6: school.ListStudents(); break;

                case 7:
                    Console.Write("Teacher ID: "); id = int.Parse(Console.ReadLine()!);
                    Console.Write("Name: "); name = Console.ReadLine() ?? "";
                    Console.Write("Subject: "); subject = Console.ReadLine() ?? "";
                    Console.Write("Phone: "); phone = Console.ReadLine() ?? "";
                    school.AddTeacher(id, name, subject, phone); break;
                case 8: school.ListTeachers(); break;

                case 9:
                    Console.Write("Course ID: "); id = int.Parse(Console.ReadLine()!);
                    Console.Write("Course name: "); name = Console.ReadLine() ?? "";
                    Console.Write("Teacher ID (0 if none): "); tid = int.Parse(Console.ReadLine()!);
                    school.AddCourse(id, name, tid); break;
                case 10: school.ListCourses(); break;
                case 11: school.ListSubjects(); break;
                case 12:
                    Console.Write("Student ID: "); sid = int.Parse(Console.ReadLine()!);
                    Console.Write("Course ID: "); cid = int.Parse(Console.ReadLine()!);
                    school.EnrollStudent(sid, cid); break;
                case 13:
                    Console.Write("Student ID: "); id = int.Parse(Console.ReadLine()!);
                    school.ShowCoursesForStudent(id); break;

                case 14:
                    Console.Write("Student ID: "); id = int.Parse(Console.ReadLine()!);
                    Console.Write("Date (YYYY-MM-DD): "); date = Console.ReadLine() ?? "";
                    Console.Write("Present? (Y/N): "); status = Console.ReadLine() ?? "";
                    school.RecordAttendance(id, date, status); break;
                case 15:
                    Console.Write("Student ID: "); id = int.Parse(Console.ReadLine()!);
                    school.AttendanceReport(id); break;

                case 16:
                    Console.Write("Student ID: "); sid = int.Parse(Console.ReadLine()!);
                    Console.Write("Course ID: "); cid = int.Parse(Console.ReadLine()!);
                    Console.Write("Marks (0-100): "); double.TryParse(Console.ReadLine(), out score);
                    school.AddMarks(sid, cid, score); break;
                case 17:
                    Console.Write("Student ID: "); id = int.Parse(Console.ReadLine()!);
                    school.ShowResult(id); break;

                case 18:
                    Console.Write("Student ID: "); id = int.Parse(Console.ReadLine()!);
                    Console.Write("Fee amount to add: "); double.TryParse(Console.ReadLine(), out amount);
                    school.AddFee(id, amount); break;
                case 19:
                    Console.Write("Student ID: "); id = int.Parse(Console.ReadLine()!);
                    Console.Write("Payment amount: "); double.TryParse(Console.ReadLine(), out amount);
                    school.PayFee(id, amount); break;
                case 20: school.UnpaidFees(); break;

                case 21:
                    Console.Write("Book ID: "); id = int.Parse(Console.ReadLine()!);
                    Console.Write("Title: "); title = Console.ReadLine() ?? "";
                    Console.Write("Author: "); author = Console.ReadLine() ?? "";
                    school.AddBook(id, title, author); break;
                case 22: school.ListBooks(); break;
                case 23:
                    Console.Write("Book ID: "); id = int.Parse(Console.ReadLine()!);
                    Console.Write("Student ID: "); sid = int.Parse(Console.ReadLine()!);
                    school.BorrowBook(id, sid); break;
                case 24:
                    Console.Write("Book ID: "); id = int.Parse(Console.ReadLine()!);
                    school.ReturnBook(id); break;

                case 25:
                    Console.Write("Notice ID: "); id = int.Parse(Console.ReadLine()!);
                    Console.Write("Title: "); title = Console.ReadLine() ?? "";
                    Console.Write("Message: "); message = Console.ReadLine() ?? "";
                    school.AddNotice(id, title, message); break;
                case 26: school.ListNotices(); break;

                case 27:
                    Console.Write("Requested student ID: "); id = int.Parse(Console.ReadLine()!);
                    Console.Write("Name: "); name = Console.ReadLine() ?? "";
                    Console.Write("Class: "); cls = Console.ReadLine() ?? "";
                    Console.Write("Phone: "); phone = Console.ReadLine() ?? "";
                    school.RequestAdmission(id, name, cls, phone); break;
                case 28: school.ProcessAdmission(); break;

                case 29:
                    Console.Write("Priority (1 low - 5 high): "); int.TryParse(Console.ReadLine(), out priority);
                    Console.Write("Task description: "); description = Console.ReadLine() ?? "";
                    school.AddTask(priority, description); break;
                case 30: school.ProcessTask(); break;
                case 31: school.ListTasks(); break;
                case 32: school.Summary(); break;
                case 0: Console.WriteLine("Goodbye."); break;
                default: Console.WriteLine("Invalid option."); break;
            }
        } while (choice != 0);
    }
}
