using System;

namespace MediBook
{
    internal class Patient : Person
    {
        private int age;

        public int Age
        {
            get { return age; }

            set
            {
                if (value < 1 || value > 120)
                {
                    throw new ArgumentException("Invalid age.");
                }

                age = value;
            }
        }

        public string Gender { get; set; }
        public string Email { get; set; }

        public Patient(int id, string fullName, string phone,
                       int age, string gender, string email)
            : base(id, fullName, phone)
        {
            Age = age;
            Gender = gender;
            Email = email;
        }

        public override string GetRole()
        {
            return "Patient";
        }

        public override string GetSummary()
        {
            return FullName + " - Age: " + Age;
        }
    }
}