using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using InternshipManagement.API.Data.Entities;
using Microsoft.Extensions.Configuration;

namespace InternshipManagement.API.Data.Context
{
    public class ApplicationDbContext
    {
        private readonly string _connectionString;

        public object Users { get; internal set; }

        public ApplicationDbContext(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") 
                ?? throw new ArgumentNullException("DefaultConnection string not found");
        }

        private MySqlConnection CreateConnection()
        {
            return new MySqlConnection(_connectionString);
        }

        // =============== طرق المستخدمين ===============
        public async Task<User> GetUserByEmailAsync(string email)
        {
            using (var connection = CreateConnection())
            {
                await connection.OpenAsync();
                var command = new MySqlCommand(
                    "SELECT * FROM users WHERE email = @email AND is_active = 1", connection);
                command.Parameters.AddWithValue("@email", email);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        return MapUser(reader);
                    }
                    return null;
                }
            }
        }

        public Task GetStudentProfileAsync(int studentId)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> IsEmailExistsAsync(string email)
        {
            using (var connection = CreateConnection())
            {
                await connection.OpenAsync();
                var command = new MySqlCommand(
                    "SELECT COUNT(*) FROM users WHERE email = @email", connection);
                command.Parameters.AddWithValue("@email", email);

                var count = Convert.ToInt32(await command.ExecuteScalarAsync());
                return count > 0;
            }
        }

        internal System.Threading.Tasks.Task GetSupervisorProfileAsync(int supervisor_id)
        {
            throw new NotImplementedException();
        }

        public async Task<int> AddUserAsync(User user)
        {
            using (var connection = CreateConnection())
            {
                await connection.OpenAsync();
                using (var transaction = await connection.BeginTransactionAsync())
                {
                    try
                    {
                        var command = new MySqlCommand(
                            @"INSERT INTO users (username, email, password_hash, user_type, first_name, last_name, phone, is_active, created_at) 
                              VALUES (@username, @email, @password_hash, @user_type, @first_name, @last_name, @phone, @is_active, @created_at);
                              SELECT LAST_INSERT_ID();", connection, transaction);
                        
                        command.Parameters.AddWithValue("@username", user.username);
                        command.Parameters.AddWithValue("@email", user.email);
                        command.Parameters.AddWithValue("@password_hash", user.password_hash);
                        command.Parameters.AddWithValue("@user_type", user.user_type);
                        command.Parameters.AddWithValue("@first_name", user.first_name);
                        command.Parameters.AddWithValue("@last_name", user.last_name);
                        command.Parameters.AddWithValue("@phone", string.IsNullOrEmpty(user.phone) ? (object)DBNull.Value : user.phone);
                        command.Parameters.AddWithValue("@is_active", user.is_active);
                        command.Parameters.AddWithValue("@created_at", user.created_at);

                        var userId = Convert.ToInt32(await command.ExecuteScalarAsync());
                        await transaction.CommitAsync();
                        return userId;
                    }
                    catch
                    {
                        await transaction.RollbackAsync();
                        throw;
                    }
                }
            }
        }

        internal System.Threading.Tasks.Task GetReportByIdAsync(int reportId)
        {
            throw new NotImplementedException();
        }

        internal Task GetEvaluationByIdAsync(int evaluationId)
        {
            throw new NotImplementedException();
        }

        public async Task<User> GetUserByIdAsync(int userId)
        {
            using (var connection = CreateConnection())
            {
                await connection.OpenAsync();
                var command = new MySqlCommand(
                    "SELECT * FROM users WHERE user_id = @user_id", connection);
                command.Parameters.AddWithValue("@user_id", userId);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        return MapUser(reader);
                    }
                    return null;
                }
            }
        }

        public async Task<bool> UpdateLastLoginAsync(int userId)
        {
            using (var connection = CreateConnection())
            {
                await connection.OpenAsync();
                var command = new MySqlCommand(
                    "UPDATE users SET last_login = @last_login WHERE user_id = @user_id", connection);
                command.Parameters.AddWithValue("@last_login", DateTime.UtcNow);
                command.Parameters.AddWithValue("@user_id", userId);

                var rowsAffected = await command.ExecuteNonQueryAsync();
                return rowsAffected > 0;
            }
        }

        internal Task<List<Message>> GetMessagesForInternshipAsync(int internshipId)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> DeleteUserAsync(int userId)
        {
            using (var connection = CreateConnection())
            {
                await connection.OpenAsync();
                var command = new MySqlCommand(
                    "DELETE FROM users WHERE user_id = @user_id", connection);
                command.Parameters.AddWithValue("@user_id", userId);

                var rowsAffected = await command.ExecuteNonQueryAsync();
                return rowsAffected > 0;
            }
        }

        // =============== طرق الطلاب ===============
        public async Task<bool> AddStudentProfileAsync(StudentProfile student)
        {
            using (var connection = CreateConnection())
            {
                await connection.OpenAsync();
                var command = new MySqlCommand(
                    @"INSERT INTO students (student_id, student_number, major, academic_year, department, gpa, enrollment_date, expected_graduation) 
                      VALUES (@student_id, @student_number, @major, @academic_year, @department, @gpa, @enrollment_date, @expected_graduation)", connection);
                
                command.Parameters.AddWithValue("@student_id", student.student_id);
                command.Parameters.AddWithValue("@student_number", student.student_number);
                command.Parameters.AddWithValue("@major", student.major);
                command.Parameters.AddWithValue("@academic_year", student.academic_year);
                command.Parameters.AddWithValue("@department", string.IsNullOrEmpty(student.department) ? (object)DBNull.Value : student.department);
                command.Parameters.AddWithValue("@gpa", student.gpa.HasValue ? (object)student.gpa.Value : DBNull.Value);
                command.Parameters.AddWithValue("@enrollment_date", student.enrollment_date.HasValue ? (object)student.enrollment_date.Value : DBNull.Value);
                command.Parameters.AddWithValue("@expected_graduation", student.expected_graduation.HasValue ? (object)student.expected_graduation.Value : DBNull.Value);

                var rowsAffected = await command.ExecuteNonQueryAsync();
                return rowsAffected > 0;
            }
        }

        internal Task<List<Report>> GetReportsByInternshipIdAsync(int internshipId)
        {
            throw new NotImplementedException();
        }

        public async Task<StudentProfile> GetStudentProfileWithUserAsync(int studentId)
        {
            using (var connection = CreateConnection())
            {
                await connection.OpenAsync();
                var command = new MySqlCommand(
                    @"SELECT s.*, u.* 
                      FROM students s 
                      JOIN users u ON s.student_id = u.user_id 
                      WHERE s.student_id = @student_id", connection);
                command.Parameters.AddWithValue("@student_id", studentId);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        return new StudentProfile
                        {
                            student_id = Convert.ToInt32(reader["student_id"]),
                            student_number = reader["student_number"].ToString(),
                            major = reader["major"].ToString(),
                            academic_year = reader["academic_year"].ToString(),
                            department = reader["department"]?.ToString(),
                            gpa = reader["gpa"] as decimal?,
                            enrollment_date = reader["enrollment_date"] as DateTime?,
                            expected_graduation = reader["expected_graduation"] as DateTime?,
                            User = MapUser(reader)
                        };
                    }
                    return null;
                }
            }
        }

        public async Task<List<StudentProfile>> GetStudentsAsync()
        {
            var students = new List<StudentProfile>();
            
            using (var connection = CreateConnection())
            {
                await connection.OpenAsync();
                var command = new MySqlCommand(
                    @"SELECT s.*, u.first_name, u.last_name, u.email, u.user_id 
                      FROM students s 
                      JOIN users u ON s.student_id = u.user_id 
                      WHERE u.is_active = 1", connection);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        students.Add(new StudentProfile
                        {
                            student_id = Convert.ToInt32(reader["student_id"]),
                            student_number = reader["student_number"].ToString(),
                            major = reader["major"].ToString(),
                            academic_year = reader["academic_year"].ToString(),
                            department = reader["department"]?.ToString(),
                            gpa = reader["gpa"] as decimal?,
                            enrollment_date = reader["enrollment_date"] as DateTime?,
                            expected_graduation = reader["expected_graduation"] as DateTime?,
                            User = new User
                            {
                                user_id = Convert.ToInt32(reader["user_id"]),
                                first_name = reader["first_name"].ToString(),
                                last_name = reader["last_name"].ToString(),
                                email = reader["email"].ToString()
                            }
                        });
                    }
                }
            }
            return students;
        }

        // =============== طرق المدرسين ===============
        public async Task<bool> AddTeacherProfileAsync(TeacherProfile teacher)
        {
            using (var connection = CreateConnection())
            {
                await connection.OpenAsync();
                var command = new MySqlCommand(
                    @"INSERT INTO teachers (teacher_id, employee_id, specialization, department, office_location, office_hours, academic_rank) 
                      VALUES (@teacher_id, @employee_id, @specialization, @department, @office_location, @office_hours, @academic_rank)", connection);
                
                command.Parameters.AddWithValue("@teacher_id", teacher.teacher_id);
                command.Parameters.AddWithValue("@employee_id", teacher.employee_id);
                command.Parameters.AddWithValue("@specialization", teacher.specialization);
                command.Parameters.AddWithValue("@department", string.IsNullOrEmpty(teacher.department) ? (object)DBNull.Value : teacher.department);
                command.Parameters.AddWithValue("@office_location", string.IsNullOrEmpty(teacher.office_location) ? (object)DBNull.Value : teacher.office_location);
                command.Parameters.AddWithValue("@office_hours", string.IsNullOrEmpty(teacher.office_hours) ? (object)DBNull.Value : teacher.office_hours);
                command.Parameters.AddWithValue("@academic_rank", string.IsNullOrEmpty(teacher.academic_rank) ? (object)DBNull.Value : teacher.academic_rank);

                var rowsAffected = await command.ExecuteNonQueryAsync();
                return rowsAffected > 0;
            }
        }

        public async Task<TeacherProfile> GetTeacherProfileWithUserAsync(int teacherId)
        {
            using (var connection = CreateConnection())
            {
                await connection.OpenAsync();
                var command = new MySqlCommand(
                    @"SELECT t.*, u.* 
                      FROM teachers t 
                      JOIN users u ON t.teacher_id = u.user_id 
                      WHERE t.teacher_id = @teacher_id", connection);
                command.Parameters.AddWithValue("@teacher_id", teacherId);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        return new TeacherProfile
                        {
                            teacher_id = Convert.ToInt32(reader["teacher_id"]),
                            employee_id = reader["employee_id"].ToString(),
                            specialization = reader["specialization"].ToString(),
                            department = reader["department"]?.ToString(),
                            office_location = reader["office_location"]?.ToString(),
                            office_hours = reader["office_hours"]?.ToString(),
                            academic_rank = reader["academic_rank"]?.ToString(),
                            User = MapUser(reader)
                        };
                    }
                    return null;
                }
            }
        }

        public async Task<List<TeacherProfile>> GetTeachersAsync()
        {
            var teachers = new List<TeacherProfile>();
            
            using (var connection = CreateConnection())
            {
                await connection.OpenAsync();
                var command = new MySqlCommand(
                    @"SELECT t.*, u.first_name, u.last_name, u.email, u.user_id 
                      FROM teachers t 
                      JOIN users u ON t.teacher_id = u.user_id 
                      WHERE u.is_active = 1", connection);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        teachers.Add(new TeacherProfile
                        {
                            teacher_id = Convert.ToInt32(reader["teacher_id"]),
                            employee_id = reader["employee_id"].ToString(),
                            specialization = reader["specialization"].ToString(),
                            department = reader["department"]?.ToString(),
                            office_location = reader["office_location"]?.ToString(),
                            office_hours = reader["office_hours"]?.ToString(),
                            academic_rank = reader["academic_rank"]?.ToString(),
                            User = new User
                            {
                                user_id = Convert.ToInt32(reader["user_id"]),
                                first_name = reader["first_name"].ToString(),
                                last_name = reader["last_name"].ToString(),
                                email = reader["email"].ToString()
                            }
                        });
                    }
                }
            }
            return teachers;
        }

        // =============== طرق مشرفي المواقع ===============
        public async Task<bool> AddSiteSupervisorProfileAsync(SiteSupervisorProfile supervisor)
        {
            using (var connection = CreateConnection())
            {
                await connection.OpenAsync();
                var command = new MySqlCommand(
                    @"INSERT INTO site_supervisors (supervisor_id, company_name, position, department, company_address, company_phone, company_email, company_website, years_of_experience, specialization) 
                      VALUES (@supervisor_id, @company_name, @position, @department, @company_address, @company_phone, @company_email, @company_website, @years_of_experience, @specialization)", connection);
                
                command.Parameters.AddWithValue("@supervisor_id", supervisor.supervisor_id);
                command.Parameters.AddWithValue("@company_name", supervisor.company_name);
                command.Parameters.AddWithValue("@position", supervisor.position);
                command.Parameters.AddWithValue("@department", string.IsNullOrEmpty(supervisor.department) ? (object)DBNull.Value : supervisor.department);
                command.Parameters.AddWithValue("@company_address", string.IsNullOrEmpty(supervisor.company_address) ? (object)DBNull.Value : supervisor.company_address);
                command.Parameters.AddWithValue("@company_phone", string.IsNullOrEmpty(supervisor.company_phone) ? (object)DBNull.Value : supervisor.company_phone);
                command.Parameters.AddWithValue("@company_email", string.IsNullOrEmpty(supervisor.company_email) ? (object)DBNull.Value : supervisor.company_email);
                command.Parameters.AddWithValue("@company_website", string.IsNullOrEmpty(supervisor.company_website) ? (object)DBNull.Value : supervisor.company_website);
                command.Parameters.AddWithValue("@years_of_experience", supervisor.years_of_experience.HasValue ? (object)supervisor.years_of_experience.Value : DBNull.Value);
                command.Parameters.AddWithValue("@specialization", string.IsNullOrEmpty(supervisor.specialization) ? (object)DBNull.Value : supervisor.specialization);

                var rowsAffected = await command.ExecuteNonQueryAsync();
                return rowsAffected > 0;
            }
        }

        public async Task<SiteSupervisorProfile> GetSupervisorProfileWithUserAsync(int supervisorId)
        {
            using (var connection = CreateConnection())
            {
                await connection.OpenAsync();
                var command = new MySqlCommand(
                    @"SELECT s.*, u.* 
                      FROM site_supervisors s 
                      JOIN users u ON s.supervisor_id = u.user_id 
                      WHERE s.supervisor_id = @supervisor_id", connection);
                command.Parameters.AddWithValue("@supervisor_id", supervisorId);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        return new SiteSupervisorProfile
                        {
                            supervisor_id = Convert.ToInt32(reader["supervisor_id"]),
                            company_name = reader["company_name"].ToString(),
                            position = reader["position"].ToString(),
                            department = reader["department"]?.ToString(),
                            company_address = reader["company_address"]?.ToString(),
                            company_phone = reader["company_phone"]?.ToString(),
                            company_email = reader["company_email"]?.ToString(),
                            company_website = reader["company_website"]?.ToString(),
                            years_of_experience = reader["years_of_experience"] as int?,
                            specialization = reader["specialization"]?.ToString(),
                            User = MapUser(reader)
                        };
                    }
                    return null;
                }
            }
        }

        public async Task<List<SiteSupervisorProfile>> GetSupervisorsAsync()
        {
            var supervisors = new List<SiteSupervisorProfile>();
            
            using (var connection = CreateConnection())
            {
                await connection.OpenAsync();
                var command = new MySqlCommand(
                    @"SELECT s.*, u.first_name, u.last_name, u.email, u.user_id 
                      FROM site_supervisors s 
                      JOIN users u ON s.supervisor_id = u.user_id 
                      WHERE u.is_active = 1", connection);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        supervisors.Add(new SiteSupervisorProfile
                        {
                            supervisor_id = Convert.ToInt32(reader["supervisor_id"]),
                            company_name = reader["company_name"].ToString(),
                            position = reader["position"].ToString(),
                            department = reader["department"]?.ToString(),
                            company_address = reader["company_address"]?.ToString(),
                            company_phone = reader["company_phone"]?.ToString(),
                            company_email = reader["company_email"]?.ToString(),
                            company_website = reader["company_website"]?.ToString(),
                            years_of_experience = reader["years_of_experience"] as int?,
                            specialization = reader["specialization"]?.ToString(),
                            User = new User
                            {
                                user_id = Convert.ToInt32(reader["user_id"]),
                                first_name = reader["first_name"].ToString(),
                                last_name = reader["last_name"].ToString(),
                                email = reader["email"].ToString()
                            }
                        });
                    }
                }
            }
            return supervisors;
        }

        // =============== طرق التدريبات ===============
        public async Task<Internship> AddInternshipAsync(Internship internship)
        {
            using (var connection = CreateConnection())
            {
                await connection.OpenAsync();
                using (var transaction = await connection.BeginTransactionAsync())
                {
                    try
                    {
                        var command = new MySqlCommand(
                            @"INSERT INTO internships (student_id, company_name, supervisor_id, teacher_id, start_date, end_date, 
                                                     duration_weeks, internship_title, internship_description, status, total_hours, created_at, updated_at)
                              VALUES (@student_id, @company_name, @supervisor_id, @teacher_id, @start_date, @end_date, @duration_weeks, 
                                      @internship_title, @internship_description, @status, @total_hours, @created_at, @updated_at);
                              SELECT LAST_INSERT_ID();", connection, transaction);
                        
                        command.Parameters.AddWithValue("@student_id", internship.student_id);
                        command.Parameters.AddWithValue("@company_name", internship.company_name);
                        command.Parameters.AddWithValue("@supervisor_id", internship.supervisor_id);
                        command.Parameters.AddWithValue("@teacher_id", internship.teacher_id);
                        command.Parameters.AddWithValue("@start_date", internship.start_date);
                        command.Parameters.AddWithValue("@end_date", internship.end_date);
                        command.Parameters.AddWithValue("@duration_weeks", internship.duration_weeks);
                        command.Parameters.AddWithValue("@internship_title", string.IsNullOrEmpty(internship.internship_title) ? (object)DBNull.Value : internship.internship_title);
                        command.Parameters.AddWithValue("@internship_description", string.IsNullOrEmpty(internship.internship_description) ? (object)DBNull.Value : internship.internship_description);
                        command.Parameters.AddWithValue("@status", internship.status);
                        command.Parameters.AddWithValue("@total_hours", internship.total_hours);
                        command.Parameters.AddWithValue("@created_at", internship.created_at);
                        command.Parameters.AddWithValue("@updated_at", internship.updated_at);

                        var internshipId = Convert.ToInt32(await command.ExecuteScalarAsync());
                        internship.internship_id = internshipId;
                        
                        await transaction.CommitAsync();
                        return internship;
                    }
                    catch
                    {
                        await transaction.RollbackAsync();
                        throw;
                    }
                }
            }
        }

        public async Task<Internship> UpdateInternshipAsync(Internship internship)
        {
            using (var connection = CreateConnection())
            {
                await connection.OpenAsync();
                var command = new MySqlCommand(
                    @"UPDATE internships SET status = @status, updated_at = @updated_at WHERE internship_id = @internship_id", connection);
                
                command.Parameters.AddWithValue("@status", internship.status);
                command.Parameters.AddWithValue("@updated_at", DateTime.UtcNow);
                command.Parameters.AddWithValue("@internship_id", internship.internship_id);

                var rowsAffected = await command.ExecuteNonQueryAsync();
                if (rowsAffected == 0)
                    throw new KeyNotFoundException($"التدريب ذو المعرف {internship.internship_id} غير موجود");
                
                return await GetInternshipByIdAsync(internship.internship_id);
            }
        }

        public async Task<Internship> GetInternshipByIdAsync(int internship_id)
        {
            using (var connection = CreateConnection())
            {
                await connection.OpenAsync();
                var command = new MySqlCommand(
                    @"SELECT * FROM internships WHERE internship_id = @internship_id", connection);
                command.Parameters.AddWithValue("@internship_id", internship_id);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        return MapInternship(reader);
                    }
                    return null;
                }
            }
        }

        public async Task<List<Internship>> GetInternshipsByStudentIdAsync(int student_id)
        {
            var internships = new List<Internship>();
            
            using (var connection = CreateConnection())
            {
                await connection.OpenAsync();
                var command = new MySqlCommand(
                    @"SELECT i.* FROM internships i WHERE i.student_id = @student_id
                      ORDER BY i.created_at DESC", connection);
                command.Parameters.AddWithValue("@student_id", student_id);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        internships.Add(MapInternship(reader));
                    }
                }
            }
            return internships;
        }

        public async Task<List<Internship>> GetInternshipsByTeacherIdAsync(int teacher_id)
        {
            var internships = new List<Internship>();
            
            using (var connection = CreateConnection())
            {
                await connection.OpenAsync();
                var command = new MySqlCommand(
                    @"SELECT i.* FROM internships i WHERE i.teacher_id = @teacher_id
                      ORDER BY i.created_at DESC", connection);
                command.Parameters.AddWithValue("@teacher_id", teacher_id);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        internships.Add(MapInternship(reader));
                    }
                }
            }
            return internships;
        }

        public async Task<List<Internship>> GetInternshipsBySupervisorIdAsync(int supervisor_id)
        {
            var internships = new List<Internship>();
            
            using (var connection = CreateConnection())
            {
                await connection.OpenAsync();
                var command = new MySqlCommand(
                    @"SELECT i.* FROM internships i WHERE i.supervisor_id = @supervisor_id
                      ORDER BY i.created_at DESC", connection);
                command.Parameters.AddWithValue("@supervisor_id", supervisor_id);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        internships.Add(MapInternship(reader));
                    }
                }
            }
            return internships;
        }

        // =============== طرق المهام ===============
        public async Task<Task> AddTaskAsync(Task task)
        {
            using (var connection = CreateConnection())
            {
                await connection.OpenAsync();
                using (var transaction = await connection.BeginTransactionAsync())
                {
                    try
                    {
                        var command = new MySqlCommand(
                            @"INSERT INTO tasks (internship_id, supervisor_id, task_title, task_description, 
                                           assigned_date, deadline, priority, status)
                              VALUES (@internship_id, @supervisor_id, @task_title, @task_description, 
                                      @assigned_date, @deadline, @priority, @status);
                              SELECT LAST_INSERT_ID();", connection, transaction);
                        
                        command.Parameters.AddWithValue("@internship_id", task.internship_id);
                        command.Parameters.AddWithValue("@supervisor_id", task.supervisor_id);
                        command.Parameters.AddWithValue("@task_title", task.task_title);
                        command.Parameters.AddWithValue("@task_description", string.IsNullOrEmpty(task.task_description) ? (object)DBNull.Value : task.task_description);
                        command.Parameters.AddWithValue("@assigned_date", task.assigned_date);
                        command.Parameters.AddWithValue("@deadline", task.deadline);
                        command.Parameters.AddWithValue("@priority", task.priority);
                        command.Parameters.AddWithValue("@status", task.status);

                        var taskId = Convert.ToInt32(await command.ExecuteScalarAsync());
                        task.task_id = taskId;
                        
                        await transaction.CommitAsync();
                        return task;
                    }
                    catch
                    {
                        await transaction.RollbackAsync();
                        throw;
                    }
                }
            }
        }

        public async Task<Task> GetTaskByIdAsync(int task_id)
        {
            using (var connection = CreateConnection())
            {
                await connection.OpenAsync();
                var command = new MySqlCommand(
                    @"SELECT * FROM tasks WHERE task_id = @task_id", connection);
                command.Parameters.AddWithValue("@task_id", task_id);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        return MapTask(reader);
                    }
                    return null;
                }
            }
        }

        public async Task<List<Task>> GetTasksByInternshipIdAsync(int internship_id)
        {
            var tasks = new List<Task>();
            
            using (var connection = CreateConnection())
            {
                await connection.OpenAsync();
                var command = new MySqlCommand(
                    @"SELECT t.*, u.first_name as supervisor_first_name, u.last_name as supervisor_last_name
                      FROM tasks t
                      JOIN users u ON t.supervisor_id = u.user_id
                      WHERE t.internship_id = @internship_id
                      ORDER BY t.assigned_date DESC", connection);
                
                command.Parameters.AddWithValue("@internship_id", internship_id);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        var task = MapTask(reader);
                        task.Supervisor = new SiteSupervisorProfile
                        {
                            supervisor_id = (int)task.supervisor_id,
                            User = new User
                            {
                                first_name = reader["supervisor_first_name"].ToString(),
                                last_name = reader["supervisor_last_name"].ToString()
                            }
                        };
                        tasks.Add(task);
                    }
                }
            }
            return tasks;
        }

        public async Task<List<Task>> GetTasksByStudentIdAsync(int student_id, string status = null)
        {
            var tasks = new List<Task>();
            
            using (var connection = CreateConnection())
            {
                await connection.OpenAsync();
                var sql = @"SELECT t.*, i.internship_title, u.first_name as supervisor_first_name, u.last_name as supervisor_last_name
                            FROM tasks t
                            JOIN internships i ON t.internship_id = i.internship_id
                            JOIN users u ON t.supervisor_id = u.user_id
                            WHERE i.student_id = @student_id";
                
                if (!string.IsNullOrEmpty(status))
                {
                    sql += " AND t.status = @status";
                }
                
                sql += " ORDER BY t.assigned_date DESC";
                
                var command = new MySqlCommand(sql, connection);
                command.Parameters.AddWithValue("@student_id", student_id);
                
                if (!string.IsNullOrEmpty(status))
                {
                    command.Parameters.AddWithValue("@status", status);
                }

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        var task = MapTask(reader);
                        task.Supervisor = new SiteSupervisorProfile
                        {
                            supervisor_id = (int)task.supervisor_id,
                            User = new User
                            {
                                first_name = reader["supervisor_first_name"].ToString(),
                                last_name = reader["supervisor_last_name"].ToString()
                            }
                        };
                        task.Internship = new Internship
                        {
                            internship_title = reader["internship_title"]?.ToString()
                        };
                        tasks.Add(task);
                    }
                }
            }
            return tasks;
        }

        public async Task<List<Task>> GetTasksBySupervisorIdAsync(int supervisor_id, string status = null)
        {
            var tasks = new List<Task>();
            
            using (var connection = CreateConnection())
            {
                await connection.OpenAsync();
                var sql = @"SELECT t.*, i.internship_title, s.student_number, u1.first_name as student_first_name, u1.last_name as student_last_name
                            FROM tasks t
                            JOIN internships i ON t.internship_id = i.internship_id
                            JOIN students s ON i.student_id = s.student_id
                            JOIN users u1 ON s.student_id = u1.user_id
                            WHERE t.supervisor_id = @supervisor_id";
                
                if (!string.IsNullOrEmpty(status))
                {
                    sql += " AND t.status = @status";
                }
                
                sql += " ORDER BY t.assigned_date DESC";
                
                var command = new MySqlCommand(sql, connection);
                command.Parameters.AddWithValue("@supervisor_id", supervisor_id);
                
                if (!string.IsNullOrEmpty(status))
                {
                    command.Parameters.AddWithValue("@status", status);
                }

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        var task = MapTask(reader);
                        task.Student = new StudentProfile
                        {
                            student_number = reader["student_number"].ToString(),
                            User = new User
                            {
                                first_name = reader["student_first_name"].ToString(),
                                last_name = reader["student_last_name"].ToString()
                            }
                        };
                        task.Internship = new Internship
                        {
                            internship_title = reader["internship_title"]?.ToString()
                        };
                        tasks.Add(task);
                    }
                }
            }
            return tasks;
        }

        // =============== طرق التقييمات ===============
        public async Task<SiteEvaluation> AddSiteEvaluationAsync(SiteEvaluation evaluation)
        {
            using (var connection = CreateConnection())
            {
                await connection.OpenAsync();
                var command = new MySqlCommand(
                    @"INSERT INTO site_evaluations (internship_id, supervisor_id, evaluation_date, professionalism_score, 
                                               technical_skills_score, communication_score, teamwork_score, problem_solving_score, 
                                               attendance_score, overall_score, strengths, areas_for_improvement, final_comments, 
                                               recommendation, is_final)
                      VALUES (@internship_id, @supervisor_id, @evaluation_date, @professionalism_score, @technical_skills_score, 
                              @communication_score, @teamwork_score, @problem_solving_score, @attendance_score, @overall_score, 
                              @strengths, @areas_for_improvement, @final_comments, @recommendation, @is_final);
                      SELECT LAST_INSERT_ID();", connection);
                
                command.Parameters.AddWithValue("@internship_id", evaluation.internship_id);
                command.Parameters.AddWithValue("@supervisor_id", evaluation.supervisor_id);
                command.Parameters.AddWithValue("@evaluation_date", evaluation.evaluation_date);
                command.Parameters.AddWithValue("@professionalism_score", evaluation.professionalism_score.HasValue ? (object)evaluation.professionalism_score.Value : DBNull.Value);
                command.Parameters.AddWithValue("@technical_skills_score", evaluation.technical_skills_score.HasValue ? (object)evaluation.technical_skills_score.Value : DBNull.Value);
                command.Parameters.AddWithValue("@communication_score", evaluation.communication_score.HasValue ? (object)evaluation.communication_score.Value : DBNull.Value);
                command.Parameters.AddWithValue("@teamwork_score", evaluation.teamwork_score.HasValue ? (object)evaluation.teamwork_score.Value : DBNull.Value);
                command.Parameters.AddWithValue("@problem_solving_score", evaluation.problem_solving_score.HasValue ? (object)evaluation.problem_solving_score.Value : DBNull.Value);
                command.Parameters.AddWithValue("@attendance_score", evaluation.attendance_score.HasValue ? (object)evaluation.attendance_score.Value : DBNull.Value);
                command.Parameters.AddWithValue("@overall_score", evaluation.overall_score.HasValue ? (object)evaluation.overall_score.Value : DBNull.Value);
                command.Parameters.AddWithValue("@strengths", string.IsNullOrEmpty(evaluation.strengths) ? (object)DBNull.Value : evaluation.strengths);
                command.Parameters.AddWithValue("@areas_for_improvement", string.IsNullOrEmpty(evaluation.areas_for_improvement) ? (object)DBNull.Value : evaluation.areas_for_improvement);
                command.Parameters.AddWithValue("@final_comments", string.IsNullOrEmpty(evaluation.final_comments) ? (object)DBNull.Value : evaluation.final_comments);
                command.Parameters.AddWithValue("@recommendation", string.IsNullOrEmpty(evaluation.recommendation) ? (object)DBNull.Value : evaluation.recommendation);
                command.Parameters.AddWithValue("@is_final", evaluation.is_final);

                var evaluationId = Convert.ToInt32(await command.ExecuteScalarAsync());
                evaluation.evaluation_id = evaluationId;
                return evaluation;
            }
        }

        // =============== طرق الزيارات ===============
        public async Task<SiteVisit> AddSiteVisitAsync(SiteVisit visit)
        {
            using (var connection = CreateConnection())
            {
                await connection.OpenAsync();
                var command = new MySqlCommand(
                    @"INSERT INTO site_visits (internship_id, teacher_id, visit_date, visit_number, visit_time, visit_duration_minutes, 
                                         participants, discussion_points, student_progress, recommendations, follow_up_required, 
                                         follow_up_actions, next_visit_date, visit_report_file_path, created_at)
                      VALUES (@internship_id, @teacher_id, @visit_date, @visit_number, @visit_time, @visit_duration_minutes, 
                              @participants, @discussion_points, @student_progress, @recommendations, @follow_up_required, 
                              @follow_up_actions, @next_visit_date, @visit_report_file_path, @created_at);
                      SELECT LAST_INSERT_ID();", connection);
                
                command.Parameters.AddWithValue("@internship_id", visit.internship_id);
                command.Parameters.AddWithValue("@teacher_id", visit.teacher_id);
                command.Parameters.AddWithValue("@visit_date", visit.visit_date);
                command.Parameters.AddWithValue("@visit_number", visit.visit_number);
                command.Parameters.AddWithValue("@visit_time", visit.visit_time.HasValue ? (object)visit.visit_time.Value : DBNull.Value);
                command.Parameters.AddWithValue("@visit_duration_minutes", visit.visit_duration_minutes.HasValue ? (object)visit.visit_duration_minutes.Value : DBNull.Value);
                command.Parameters.AddWithValue("@participants", string.IsNullOrEmpty(visit.participants) ? (object)DBNull.Value : visit.participants);
                command.Parameters.AddWithValue("@discussion_points", string.IsNullOrEmpty(visit.discussion_points) ? (object)DBNull.Value : visit.discussion_points);
                command.Parameters.AddWithValue("@student_progress", string.IsNullOrEmpty(visit.student_progress) ? (object)DBNull.Value : visit.student_progress);
                command.Parameters.AddWithValue("@recommendations", string.IsNullOrEmpty(visit.recommendations) ? (object)DBNull.Value : visit.recommendations);
                command.Parameters.AddWithValue("@follow_up_required", visit.follow_up_required);
                command.Parameters.AddWithValue("@follow_up_actions", string.IsNullOrEmpty(visit.follow_up_actions) ? (object)DBNull.Value : visit.follow_up_actions);
                command.Parameters.AddWithValue("@next_visit_date", visit.next_visit_date.HasValue ? (object)visit.next_visit_date.Value : DBNull.Value);
                command.Parameters.AddWithValue("@visit_report_file_path", string.IsNullOrEmpty(visit.visit_report_file_path) ? (object)DBNull.Value : visit.visit_report_file_path);
                command.Parameters.AddWithValue("@created_at", visit.created_at);

                var visitId = Convert.ToInt32(await command.ExecuteScalarAsync());
                visit.visit_id = visitId;
                return visit;
            }
        }

        // =============== طرق التقارير ===============
        public async Task<Report> AddReportAsync(Report report)
        {
            using (var connection = CreateConnection())
            {
                await connection.OpenAsync();
                var command = new MySqlCommand(
                    @"INSERT INTO reports (internship_id, task_id, report_title, report_description, report_file_path, 
                                     report_file_name, file_size, report_type, submission_date, report_period, status, 
                                     teacher_feedback, supervisor_feedback, teacher_feedback_date, supervisor_feedback_date, grade)
                      VALUES (@internship_id, @task_id, @report_title, @report_description, @report_file_path, 
                              @report_file_name, @file_size, @report_type, @submission_date, @report_period, @status, 
                              @teacher_feedback, @supervisor_feedback, @teacher_feedback_date, @supervisor_feedback_date, @grade);
                      SELECT LAST_INSERT_ID();", connection);
                
                command.Parameters.AddWithValue("@internship_id", report.internship_id);
                command.Parameters.AddWithValue("@task_id", report.task_id.HasValue ? (object)report.task_id.Value : DBNull.Value);
                command.Parameters.AddWithValue("@report_title", report.report_title);
                command.Parameters.AddWithValue("@report_description", string.IsNullOrEmpty(report.report_description) ? (object)DBNull.Value : report.report_description);
                command.Parameters.AddWithValue("@report_file_path", string.IsNullOrEmpty(report.report_file_path) ? (object)DBNull.Value : report.report_file_path);
                command.Parameters.AddWithValue("@report_file_name", string.IsNullOrEmpty(report.report_file_name) ? (object)DBNull.Value : report.report_file_name);
                command.Parameters.AddWithValue("@file_size", report.file_size.HasValue ? (object)report.file_size.Value : DBNull.Value);
                command.Parameters.AddWithValue("@report_type", report.report_type);
                command.Parameters.AddWithValue("@submission_date", report.submission_date);
                command.Parameters.AddWithValue("@report_period", string.IsNullOrEmpty(report.report_period) ? (object)DBNull.Value : report.report_period);
                command.Parameters.AddWithValue("@status", report.status);
                command.Parameters.AddWithValue("@teacher_feedback", string.IsNullOrEmpty(report.teacher_feedback) ? (object)DBNull.Value : report.teacher_feedback);
                command.Parameters.AddWithValue("@supervisor_feedback", string.IsNullOrEmpty(report.supervisor_feedback) ? (object)DBNull.Value : report.supervisor_feedback);
                command.Parameters.AddWithValue("@teacher_feedback_date", report.teacher_feedback_date.HasValue ? (object)report.teacher_feedback_date.Value : DBNull.Value);
                command.Parameters.AddWithValue("@supervisor_feedback_date", report.supervisor_feedback_date.HasValue ? (object)report.supervisor_feedback_date.Value : DBNull.Value);
                command.Parameters.AddWithValue("@grade", report.grade.HasValue ? (object)report.grade.Value : DBNull.Value);

                var reportId = Convert.ToInt32(await command.ExecuteScalarAsync());
                report.report_id = reportId;
                return report;
            }
        }

        // =============== طرق الاختبار والصحة ===============
        public async Task<bool> CheckDatabaseConnectionAsync()
        {
            try
            {
                using (var connection = CreateConnection())
                {
                    await connection.OpenAsync();
                    return connection.State == ConnectionState.Open;
                }
            }
            catch
            {
                return false;
            }
        }

        // =============== دوال مساعدة ===============
        private User MapUser(System.Data.Common.DbDataReader reader)
        {
            return new User
            {
                user_id = Convert.ToInt32(reader["user_id"]),
                username = reader["username"].ToString(),
                email = reader["email"].ToString(),
                password_hash = reader["password_hash"].ToString(),
                user_type = reader["user_type"].ToString(),
                first_name = reader["first_name"].ToString(),
                last_name = reader["last_name"].ToString(),
                phone = reader["phone"]?.ToString(),
                created_at = Convert.ToDateTime(reader["created_at"]),
                is_active = Convert.ToBoolean(reader["is_active"]),
                last_login = reader["last_login"] as DateTime?,
                profile_image = reader["profile_image"]?.ToString()
            };
        }

        private Internship MapInternship(System.Data.Common.DbDataReader reader)
        {
            return new Internship
            {
                internship_id = Convert.ToInt32(reader["internship_id"]),
                student_id = Convert.ToInt32(reader["student_id"]),
                company_name = reader["company_name"].ToString(),
                supervisor_id = Convert.ToInt32(reader["supervisor_id"]),
                teacher_id = Convert.ToInt32(reader["teacher_id"]),
                start_date = Convert.ToDateTime(reader["start_date"]),
                end_date = Convert.ToDateTime(reader["end_date"]),
                duration_weeks = Convert.ToInt32(reader["duration_weeks"]),
                internship_title = reader["internship_title"]?.ToString(),
                internship_description = reader["internship_description"]?.ToString(),
                status = reader["status"].ToString(),
                total_hours = Convert.ToInt32(reader["total_hours"]),
                created_at = Convert.ToDateTime(reader["created_at"]),
                updated_at = Convert.ToDateTime(reader["updated_at"])
            };
        }

        private Task MapTask(System.Data.Common.DbDataReader reader)
        {
            return new Task
            {
                task_id = Convert.ToInt32(reader["task_id"]),
                internship_id = Convert.ToInt32(reader["internship_id"]),
                supervisor_id = reader["supervisor_id"] as int?,
                task_title = reader["task_title"].ToString(),
                task_description = reader["task_description"]?.ToString(),
                assigned_date = Convert.ToDateTime(reader["assigned_date"]),
                deadline = reader["deadline"] as DateTime?,
                priority = reader["priority"].ToString(),
                status = reader["status"].ToString(),
                completion_date = reader["completion_date"] as DateTime?,
                student_notes = reader["student_notes"]?.ToString(),
                supervisor_feedback = reader["supervisor_feedback"]?.ToString()
            };
        }

        public class Task
        {
            public int task_id { get; set; }           // ← snake_case (للمطابقة مع DB)
            public int internship_id { get; set; }
            public int? supervisor_id { get; set; }
            public string task_title { get; set; } = string.Empty;
            public string task_description { get; set; } = string.Empty;
            public DateTime assigned_date { get; set; }
            public DateTime? deadline { get; set; }
            public string priority { get; set; } = "Medium";
            public string status { get; set; } = "Pending";
            public DateTime? completion_date { get; set; }
            public string? student_notes { get; set; }
            public string? supervisor_feedback { get; set; }

            // Navigation properties (اختياري — لكن اسمها PascalCase)
            public SiteSupervisorProfile? Supervisor { get; set; }
            public Internship? Internship { get; set; }
            public StudentProfile? Student { get; set; }
        }


    }
}