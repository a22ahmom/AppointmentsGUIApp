using System;
using System.Collections.Generic;
using System.Text;

namespace AppointmentsApp
{
    class BookingManager
    {
        private Appointment[] appointmentList;  // The array containing all appointment objects.
        private int numOfElements = 0;  // A counter for number of appointments in the array.

        /// <summary>
        /// A constructor of the BookingManager class that specifies the maximum number of 
        /// elements in appointmentList.
        /// </summary>
        /// <param name="maxElements">Sets the maximum number of elements in the array.</param>
        public BookingManager(int maxElements)
        {
            appointmentList = new Appointment[maxElements];
        }

        /// <summary>
        /// Attempts to add a new appointment in the appointmentList array by receiving the object.       
        /// </summary>
        /// <param name="newAppointment">The appointment object to be added in the array.</param>
        /// <returns>Returns true if appointment is successfully added, otherwise false with a message box.</returns>
        public bool AddNewAppointment(Appointment newAppointment)
        {
            // Checks if the new appointment is not null
            // and if the number of elements in the array is less than the length of the array.
            bool conditionValid = (newAppointment != null) && (numOfElements < appointmentList.Length);   

            // If conditionValid is true, the new appointment is added in the array.
            if (conditionValid)
            {
                appointmentList[numOfElements] = newAppointment;
                numOfElements++;
                return true;
            }
            else
            {
                MessageBox.Show("The maximum size of the list has been reached!");
                return false;
            }
        }

        /// <summary>
        /// Attempts to add a new appointment in the appointmentList array by receiving the first name,
        /// last name, and appointment date and time.
        /// </summary>
        /// <param name="firstName">Sets the first name of the patient.</param>
        /// <param name="lastName">Sets the last name of the patient.</param>
        /// <param name="appointDateAndTime">Sets the date and time of the appointment.</param>
        /// <returns>Returns true if appointment is successfully added, otherwise false with a message box.</returns>
        public bool AddNewAppointment(string firstName, string lastName, DateTime appointDateAndTime)
        {
            // Creates a new appointment object with the received parameters.
            Appointment newappointment = new Appointment(firstName, lastName, appointDateAndTime);

            int arrayCapacity = appointmentList.Length; // Returns the length of the array.
            bool conditionValid = (numOfElements < arrayCapacity);  // Checks if # of elements in the array is
                                                                    // less than the length of the array.

            // If conditionValid is true, the new appointment is added in the array.
            if (conditionValid)
            {
                appointmentList[numOfElements] = newappointment;
                numOfElements++;
                return true;
            }
            else
            {
                MessageBox.Show("The maximum size of the list has been reached!");
                return false;
            }
        }

        /// <summary>
        /// Property connected to instance variable numOfElements.
        /// </summary>
        public int NumOfElements
        {
            /// Provides read-access and returns the number of elements in the appointmentList array.
            get
            {
                return numOfElements;
            }
        }

        /// <summary>
        /// Retrieves the appointment object at the specified zero-based index from the appointment list.
        /// </summary>
        /// <param name="index">The zero-based index in the appointment list.</param>
        /// <returns>Returns the object at the specified index, otherwise null.</returns>
        public Appointment GetAppointment(int index)
        {
            // Checks if the index is valid using the CheckIndex method.
            if(CheckIndex(index))
            {
                return appointmentList[index];  // Returns the appointment object at the specified index.
            }
            else
            {
                MessageBox.Show("Invalid index");
                return null;
            }
        }

        /// <summary>
        /// Changes the appointment object at the specified zero-based index in the appointmentList
        /// with the received appointment object.
        /// </summary>
        /// <param name="index">The index of the object in the appointmentList.</param>
        /// <param name="appointment">The new appointment object to replace with in the appointmentList.</param>
        /// <returns>Returns true if the new appointment object is replaced, otherwise false.</returns>
        public bool ChangeAtIndex(int index, Appointment appointment)
        {
            bool flag = true;

            // Checks if the index is valid and the received appointment object is not null.
            if ((CheckIndex(index)) && (appointment != null))
            {
                appointmentList[index] = appointment;
            }
            else
            {
                flag = false;
            }
            return flag;
        }

        /// <summary>
        /// Determines whether the specified index is within the valid range of the appointmentList array.
        /// </summary>
        /// <param name="index">The index of the appointment object in the array.</param>
        /// <returns>Returns true if the index is within valid range, otherwise false.</returns>
        public bool CheckIndex(int index)
        {
            // The index cannot be -1 and must be less than the length of the array.
            bool validateIndexRange = (index >= 0 && index < appointmentList.Length);
            return validateIndexRange;
        }

        /// <summary>
        /// Removes an appointment object from the array of appointmentList 
        /// based on the index of the element in the array.
        /// </summary>
        /// <param name="index">The index of the element in the array to be removed.</param>
        public void RemoveAppointment(int index)
        {
            bool isValid = true;

            // Checks if the index is valid using the CheckIndex method.
            if (CheckIndex(index))
            {
                appointmentList[index] = null;
                numOfElements--;
                ShiftElementsOneStepToLeft(index);
            }
        }

        /// <summary>
        /// Shifts all elements in the appointmentList array 
        /// one step to the left starting from the specified index.
        /// </summary>
        /// <param name="index">The index of the element in the array to shift to the left.</param>
        public void ShiftElementsOneStepToLeft(int index)
        {
            // Loops through the array starting from the index + 1 and shifts each element one step to the left.
            for (int i = index + 1; i < appointmentList.Length; i++)
            {
                appointmentList[i - 1] = appointmentList[i];    // Shifts the element one step to the left.   
                appointmentList[i] = null;  // Sets the last element to null after shifting.
            }
        }

        /// <summary>
        /// Populates a 2D string array with the information of the appointment object.
        /// Filters appointments based on the selected care type with the care type of the apppointment object.
        /// </summary>
        /// <param name="careType">The selected care type entered through the interface.</param>
        /// <returns>Returns a 2D string array of the matched appointments based on care type.</returns>
        public string[,] FilterByCareProvider(CareType careType)
        {
            // A 2D string array to store the information of the matched appointments.
            // Rows represent number of appointments (numOfElements)
            // Columns represent (last name, first name, visit type, care type, appointment date and time, notes)
            string[,] tableResult = new string[numOfElements, 6];
                 
            // Loops through the appointmentList array and compares the care type 
            // of the appointment object with the selected care type.
            for (int i = 0; i <= numOfElements - 1; i++)
            {
                Appointment appointment = GetAppointment(i);    // Retrieves the appointment object at the specified index.

                if (careType == appointment.CareType)
                {
                    tableResult[i, 0] = appointmentList[i].LastName;
                    tableResult[i, 1] = appointmentList[i].FirstName;
                    tableResult[i, 2] = appointmentList[i].VisitType.ToString();
                    tableResult[i, 3] = appointmentList[i].CareType.ToString();
                    tableResult[i, 4] = appointmentList[i].AppointmentDateAndTime.ToString();
                    tableResult[i, 5] = appointmentList[i].Notes;                    
                }
            }
            return tableResult;
        }

        /// <summary>
        /// Populates a 2D string array with the information of the appointment object.
        /// Filters appointments based on the selected month with the month of the apppointment object.
        /// </summary>
        /// <param name="months">The selected month entered through the interface.</param>
        /// <returns>Returns a 2D string array of the matched appointments based on month.</returns>
        public string[,] FilterByMonths(Months months)
        {
            string[,] tableResult = new string[numOfElements, 6];

            for (int i = 0; i <= numOfElements - 1; i++)
            {
                Appointment appointment = GetAppointment(i);

                // Because Months enum starts with 0 for January, we need to subtract 1
                // from the month of the appointment date and time
                if (months == (Months)appointment.AppointmentDateAndTime.Month - 1)
                {
                    tableResult[i, 0] = appointmentList[i].LastName;
                    tableResult[i, 1] = appointmentList[i].FirstName;
                    tableResult[i, 2] = appointmentList[i].VisitType.ToString();
                    tableResult[i, 3] = appointmentList[i].CareType.ToString();
                    tableResult[i, 4] = appointmentList[i].AppointmentDateAndTime.ToString();
                    tableResult[i, 5] = appointmentList[i].Notes;
                }
            }
            return tableResult;
        }

        /// <summary>
        /// Retrieves an array of string representations for all current appointments in the list.
        /// </summary>
        /// <returns>Returns a string array of all current appointments in the list.</returns>
        public string[] GetInfoStrings()
        {
            // Stores string representations of all current appointments in the list.
            // The length is equal to the numberOfElements in the appointmentList array.
            string[] infoInStrings = new string[numOfElements];

            // Loops through the appointmentList array and populates the infoInStrings array
            // with the string representation of each appointment object.
            for (int i = 0; i < numOfElements; i++)
            {
                infoInStrings[i] = appointmentList[i].ToString();
            }

            return infoInStrings;
        }

        /// <summary>
        /// Generates a formatted string containing information about a patient's visit, including their name, visit
        /// type, care type, appointment date and time, and any additional notes.
        /// </summary>
        /// <param name="lastName">Sets the last name of the patient.</param>
        /// <param name="firstName">Sets the first name of the patient.</param>
        /// <param name="visitType">Sets the visit type of the appointment.</param>
        /// <param name="careType">Sets the care type of the appointment.</param>
        /// <param name="appointmentDateAndTime">Sets the date and time of the appointment.</param>
        /// <param name="notes">Sets additional notes about the appointment.</param>
        /// <returns>Returns a formatted string if all conditions are true, otherwise null.</returns>
        public string GetInfoStrings(string lastName, string firstName, string visitType, 
                                       string careType, string appointmentDateAndTime, string notes)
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

            string dateStr = "";
            string timeStr = "";
            string finalStrOutput = "";
            string visitStaff = $"{visitType}, {careType}";

            // Formatting date to "yyyy-MM-dd" and time to "HH:mm"
            // if the appointmentDateAndTime can be parsed as a DateTime.
            if (DateTime.TryParse(appointmentDateAndTime, out DateTime date))
            {
                dateStr = date.ToString("yyyy-MM-dd");
            }

            if (DateTime.TryParse(appointmentDateAndTime, out DateTime time))
            {
                timeStr = time.ToString("HH:mm");
            }
            
            // Validation to check if all required information is present and not empty.
            bool isValidInfo = (!string.IsNullOrEmpty(firstAndLastNameStr));
            isValidInfo = (isValidInfo) && (!string.IsNullOrEmpty(visitStaff));
            isValidInfo = (isValidInfo) && (!string.IsNullOrEmpty(dateStr));
            isValidInfo = (isValidInfo) && (!string.IsNullOrEmpty(timeStr));
            isValidInfo = (isValidInfo) && (!string.IsNullOrEmpty(notesStr));

            finalStrOutput = $"{firstAndLastNameStr,-20} {visitStaff,-32} {dateStr,-17} {timeStr,-10} {notesStr}";

            // If all conditions are true, the final formatted string is returned, otherwise null is returned.
            if (isValidInfo)
            {
                return finalStrOutput;
            }
            else
            {
                return null;
            }
        }
    }
}