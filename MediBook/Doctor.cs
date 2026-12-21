using System;

namespace MediBook
{
    internal class Doctor : Person
    {
        public string Specialty { get; set; }

        private decimal fee;

        public decimal Fee
        {
            get { return fee; }

            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Fee cannot be negative.");
                }

                fee = value;
            }
        }

        public Doctor(int id, string fullName, string phone,
                      string specialty, decimal fee)
            : base(id, fullName, phone)
        {
            Specialty = specialty;
            Fee = fee;
        }

        public override string GetRole()
        {
            return "Doctor";
        }

        public override string GetSummary()
        {
            return FullName + " - " + Specialty;
        }
    }
}