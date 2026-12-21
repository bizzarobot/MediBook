namespace MediBook
{
    internal abstract class Person
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }

        public Person(int id, string fullName, string phone)
        {
            Id = id;
            FullName = fullName;
            Phone = phone;
        }

        public abstract string GetRole();

        public virtual string GetSummary()
        {
            return FullName + " - " + Phone;
        }
    }
}