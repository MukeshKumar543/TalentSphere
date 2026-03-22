namespace InfoSoftModel
{
    public class EmployeeModel
    {
        public int Id { get; set; }
        public string EmployeeName { get; set; }
        public string Email { get; set; }
        public string PhoneNo { get; set; }
        public string Gender { get; set; }
        public string Department { get; set; }
        public bool IsActive { get; set; }
        public string CreatedDate { get; set; }

    }
    //public class EmployeeList
    //{
    //    public IEnumerable<Employee> Employees { get; set; }
    //    public int MaleCount { get; set; }
    //    public int FemaleCount { get; set; }
    //}
}
