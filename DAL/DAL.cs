using EntityLayer;
using Microsoft.Data.SqlClient;
namespace DAL
{
    public class DAL
    {
        SqlConnection connection;
        SqlCommand command;
        public string GetConnectionString()
        {
            return "server=.;database=EmpDb;integrated security=true;TrustServerCertificate=true";

        }
        public SqlConnection GetSQlConnection()
        {
            return new SqlConnection(GetConnectionString());
        }
        public List<Employee> GetEmployees()
        {
            List<Employee> employees = null;
            using (connection = GetSQlConnection())
            {
                using (command = new SqlCommand())
                {
                    command.CommandText = "select * from Employee";
                    command.Connection = connection;
                    // following method establishes connection with database
                    connection.Open();
                    // followinh method is used to run query (select) on database
                    SqlDataReader reader = command.ExecuteReader();
                    if (reader.HasRows) // to check whether reader gets records from database
                    {
                        employees = new List<Employee>();
                        while (reader.Read())
                        {
                            employees.Add(new Employee()
                            {
                                Id = (int)reader["id"],
                                Name = reader["name"].ToString(),
                                Address = reader["address"].ToString(),
                                Dept = reader["dept"].ToString(),
                                Age = (int)reader["age"]
                            });
                        }
                    }

                    reader.Close();
                    connection.Close();

                }
            }
            return employees;
        }
        public Employee GetEmployeeById(int id)
        {
            Employee employee = null;
            using (connection = GetSQlConnection())
            {
                using (command = new SqlCommand())
                {
                    command.CommandText = "select * from Employee where id={id}";
                    command.Connection = connection;
                    // following method establishes connection with database
                    connection.Open();
                    // followinh method is used to run query (select) on database
                    SqlDataReader reader = command.ExecuteReader();
                    if (reader.HasRows) // to check whether reader gets records from database
                    {

                        reader.Read();
                        //employee = new Employee();
                        //employee.Name = reader["name"].ToString();
                        //employee.Age = (int)reader["age"];
                        employee = new Employee()
                        {
                            Id = (int)reader["id"],
                            Name = reader["name"].ToString(),
                            Address = reader["address"].ToString(),
                            Dept = reader["dept"].ToString(),
                            Age = (int)reader["age"]
                        };

                    }

                    reader.Close();
                    connection.Close();
                }
            }
            return employee;
        }


        public int DeleteEmployee(int id)
        {
            connection = GetSQlConnection();
            command = new SqlCommand();
            command.CommandText = $"delete employee where id = {id}";
            command.Connection = connection;
            connection.Open();
            int count = command.ExecuteNonQuery(); // this method is used to perform insert/delete/update on database
            connection.Close();
            command.Dispose();
            connection.Dispose();
            return count;
        }
        public int EditEmployee(int id, Employee employee)
        {
            int count = 0;
            using (connection = GetSQlConnection())
            {
                using (command = new SqlCommand())

                {
                    command.CommandText = $"update  employee set  address='{employee.Address}',dept='{employee.Dept} where id = {id}";
                    command.Connection = connection;
                    connection.Open();
                    count = command.ExecuteNonQuery(); // this method is used to perform insert/delete/update on database
                    connection.Close();
                }
            }
            return count;
        }

        public int AddEmployee(Employee employee)
        {
            int count = 0;
            using (connection = GetSQlConnection())
            {
                using (command = new SqlCommand())
                {
                    command.CommandText = $"insert into employee(name, address, age, dept) " +
                        $"values ('{employee.Name}', '{employee.Address}', {employee.Age}, '{employee.Dept}')";
                    command.Connection = connection;
                    connection.Open();
                    count = command.ExecuteNonQuery(); // this method is used to perform insert/delete/update on database
                    connection.Close();
                }
            }
            return count;
        }

        public int GetEmployeesCount()
        {
            int count = 0;
            using (connection = GetSQlConnection())
            {
                using (command = new SqlCommand())
                {
                    command.CommandText = "select count(*) from Employee";
                    command.Connection = connection;
                    // following method establishes connection with database
                    connection.Open();
                    // followinh method is used to run query (select) on database
                    
                    count = (int)command.ExecuteScalar();


                    connection.Close();
                }
            }
            return count;

        }
    }

}