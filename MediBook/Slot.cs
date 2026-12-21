using System;

namespace MediBook
{
    internal class Slot
    {
        public int SlotId { get; set; }
        public int DoctorId { get; set; }
        public DateTime SlotDate { get; set; }
        public string SlotTime { get; set; }

        public Slot(int slotId, int doctorId,
                    DateTime date, string time)
        {
            SlotId = slotId;
            DoctorId = doctorId;
            SlotDate = date;
            SlotTime = time;
        }
    }
}