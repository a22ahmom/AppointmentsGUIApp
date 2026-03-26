using System;
using System.Collections.Generic;
using System.Text;

namespace AppointmentsApp
{
    class Appointment
    {
        private string firstName;                   // The patient's first name
        private string lastName;                    // The patient's last name
        private DateTime appointmentDateAndTime;    // The date and time of the appointment
        private VisitType visitType;                // The type of visit
        private CareType careType;                  // The type of care needed
        private string notes;                       // Additional notes about the appointment        

        // Constructor with three parameters 
        // to initialize firstName, lastName, and appointmentDateAndTime
        public Appointment(string firstName, string lastName, DateTime appointmentDateAndTime)
        {
            this.firstName = firstName;
            this.lastName = lastName;
            this.appointmentDateAndTime = appointmentDateAndTime;

            // Initializing to default values
            this.visitType = VisitType.RoutineCheck;
            this.careType = CareType.Doctor;
            this.notes = string.Empty;
        }

        // Property connected to instance variable firstName with validation
        public string FirstName 
        {
            // Provides read-access and returns value of firstName
            get 
            { 
                return firstName; 
            }
            // Provdies write-access and changes value of firstName
            set 
            {
                if (!string.IsNullOrEmpty(value))
                {
                    firstName = value;
                }
                else
                {
                    firstName = string.Empty;
                }
            }
        }

        // Property connected to instance variable lastName with validation
        public string LastName
        {
            // Provides read-access and returns value of lastName
            get
            {
                return lastName;
            }
            // Provdies write-access and changes value of lastName
            set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    lastName = value;
                }
                else
                {
                    lastName = string.Empty;
                }
            }
        }

        // Property connected to instance variable appointmentDateAndTime with validation
        public DateTime AppointmentDateAndTime
        {
            // Provides read-access and returns value of appointmentDateAndTime
            get
            {
                return appointmentDateAndTime;
            }
            // Provdies write-access and changes value of appointmentDateAndTime
            set
            {
                if (value > DateTime.Now)
                {
                    appointmentDateAndTime = value;
                }
                else
                {
                    appointmentDateAndTime = DateTime.Now;
                }
            }
        }

        // Property connected to instance variable visitType
        public VisitType VisitType
        {
            // Provides read-access and returns value of visitType
            get
            {
                return visitType;
            }
            // Provides write-access and changes value of visitType
            set
            {
                visitType = value;
            }
        }

        // Property connected to instance variable careType
        public CareType CareType
        {
            // Provides read-access and returns value of careType
            get
            {
                return careType;
            }
            // Provides write-access and changes value of careType
            set
            {
                careType = value;
            }
        }

        // Property connected to instance variable notes with validation
        public string Notes
        {
            // Provides read-access and returns value of notes
            get
            {
                return notes;
            }
            // Provdies write-access and changes value of notes
            set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    notes = value;
                }
                else
                {
                    notes = string.Empty;
                }
            }
        }

        /// <summary>
        /// Returns a formatted string that represents the appointment, including the patient's name,
        /// visit type, care type, date and time of the appointment, and additional notes.      
        /// </summary>
        /// <returns>Returns a formatted string of the appointment with string interpolation.</returns>
        public override string ToString()
        {            
            string firstAndLastNameStr = $"{lastName} {firstName}";
            string notesStr = $"{notes}";

            // Truncating firstName and lastName to 16 characters.
            int sizeOfFirstandLastName = Math.Min(16, firstAndLastNameStr.Length);
            firstAndLastNameStr = firstAndLastNameStr.Substring(0, sizeOfFirstandLastName);

            // Truncating notes to 6 characters.
            int sizeOfNotes = Math.Min(6, notesStr.Length);
            notesStr = notesStr.Substring(0, sizeOfNotes);

            // Checks if the length of Notes is larger than zero
            // If it is its formatted accordingly, otherwise null is returned as a string.
            // 5 represents the maximum length from 0-5 or (6)
            if (notesStr.Length > 5)
            {
                notesStr = notesStr + "...";
            }
            else
            {
                notesStr = "Null";
            }

            string visitStaff = $"{visitType}, {careType}";
            string dateStr = appointmentDateAndTime.ToString("yyyy-MM-dd"); // Formatting date to "yyyy-MM-dd"
            string timeStr = appointmentDateAndTime.ToString("HH:mm");      // Formatting time to "HH:mm"
            
            // Formatting the final output string with specified widths for each field
            string finalStrOutput = $"{firstAndLastNameStr,-20} {visitStaff,-32} {dateStr,-17} {timeStr,-10} {notesStr}";
            return finalStrOutput;
        }
    }
}