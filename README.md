# 🏥 Hospital Appointment System — Project Requirements

A web-based medical scheduling application built using **ASP.NET Core MVC** [1].

---

## 🟢 Mandatory Requirements

### 1️⃣ Home Page
* Must contain **two main action buttons** [1]:
  * **Make Appointment** [1]
  * **View Appointments** [1]

### 2️⃣ Doctors Page
* Displays a **list of all available doctors** [1].
* **Filtering Options** [1]:
  * Filter by **Doctor Name** [1]
  * Filter by **Specialization** [1]
* **Pagination** to navigate through doctor records [1].
* **Doctor Cards** displaying [2]:
  * Doctor Image [2]
  * Doctor Name [2]
  * Specialization [2]
  * **Book Appointment** button [2]

### 3️⃣ Book Appointment Page
* Contains a booking form with the following fields [2]:
  * **Patient Name** [2]
  * **Date** [2]
  * **Time** [2]
* **Form Submission Behavior** [2]:
  * Saves the reservation into the **Appointments table** [2].
  * Redirects the user to the **Appointments page** [2].

### 4️⃣ Appointments Page
* Displays **all booked appointments** with the following details [2]:
  * Patient Name [2]
  * Doctor Name [2]
  * Specialization [2]
  * Appointment Date [2]
  * Appointment Time [2]

---

## 🔵 Optional (Bonus) Requirements

1. **Date Restrictions:** Available booking days are restricted from **Sunday → Thursday** only [3].
2. **Time Slots:** Available time slots are set at **30-minute intervals** from **9:00 AM → 4:30 PM** [3].
3. **Prevent Double Booking:** Automatically checks and prevents booking the same doctor at the same date and time slot [3].
4. **Styling (UI/UX):** Modern and clean interface styling implemented using **Bootstrap** [4].
