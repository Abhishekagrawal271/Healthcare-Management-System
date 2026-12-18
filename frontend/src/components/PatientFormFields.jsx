/**
 * Reusable patient demographic input fields used by Manual Registration,
 * AI Registration review, and Edit Demographics modal.
 */
export const EMPTY_PATIENT_FORM = {
  fullName: '',
  dateOfBirth: '',
  age: '',
  gender: 'Female',
  phone: '',
  email: '',
  address: '',
  emergencyContact: '',
  bloodGroup: '',
  insuranceProvider: '',
  insurancePolicyNumber: '',
};

export function calculateAgeFromDob(dobValue) {
  if (!dobValue) return '';
  const dob = new Date(dobValue);
  if (Number.isNaN(dob.getTime())) return '';
  const today = new Date();
  let age = today.getFullYear() - dob.getFullYear();
  const m = today.getMonth() - dob.getMonth();
  if (m < 0 || (m === 0 && today.getDate() < dob.getDate())) {
    age--;
  }
  return age >= 0 ? String(age) : '';
}

export default function PatientFormFields({ form, onChange }) {
  const handleFieldChange = (e) => {
    const { name, value } = e.target;
    if (name === 'dateOfBirth') {
      const autoAge = calculateAgeFromDob(value);
      onChange({
        ...form,
        dateOfBirth: value,
        age: autoAge !== '' ? autoAge : form.age,
      });
      return;
    }
    onChange({ ...form, [name]: value });
  };

  return (
    <div className="form-grid">
      <div className="form-group">
        <label>Full Name *</label>
        <input
          type="text"
          name="fullName"
          value={form.fullName}
          onChange={handleFieldChange}
          placeholder="e.g., Aarav Sharma"
          required
        />
      </div>

      <div className="form-group">
        <label>Date of Birth</label>
        <input
          type="date"
          name="dateOfBirth"
          value={form.dateOfBirth}
          onChange={handleFieldChange}
        />
      </div>

      <div className="form-group">
        <label>Age *</label>
        <input
          type="number"
          name="age"
          min="0"
          max="130"
          value={form.age}
          onChange={handleFieldChange}
          placeholder="e.g., 32"
          required
        />
      </div>

      <div className="form-group">
        <label>Gender *</label>
        <select name="gender" value={form.gender} onChange={handleFieldChange} required>
          <option value="Female">Female</option>
          <option value="Male">Male</option>
          <option value="Other">Other</option>
        </select>
      </div>

      <div className="form-group">
        <label>Phone Number *</label>
        <input
          type="text"
          name="phone"
          value={form.phone}
          onChange={handleFieldChange}
          placeholder="e.g., +91 98765 43210"
          required
        />
      </div>

      <div className="form-group">
        <label>Email Address</label>
        <input
          type="email"
          name="email"
          value={form.email}
          onChange={handleFieldChange}
          placeholder="e.g., patient@email.com"
        />
      </div>

      <div className="form-group">
        <label>Blood Group</label>
        <select name="bloodGroup" value={form.bloodGroup} onChange={handleFieldChange}>
          <option value="">Select blood group</option>
          {['A+', 'A-', 'B+', 'B-', 'AB+', 'AB-', 'O+', 'O-'].map((bg) => (
            <option key={bg} value={bg}>
              {bg}
            </option>
          ))}
        </select>
      </div>

      <div className="form-group">
        <label>Emergency Contact</label>
        <input
          type="text"
          name="emergencyContact"
          value={form.emergencyContact}
          onChange={handleFieldChange}
          placeholder="e.g., Sunita Sharma - +91 98765 11223"
        />
      </div>

      <div className="form-group form-span-2">
        <label>Residential Address</label>
        <input
          type="text"
          name="address"
          value={form.address}
          onChange={handleFieldChange}
          placeholder="House No, Street, City, State, PIN"
        />
      </div>

      <div className="form-group">
        <label>Insurance Provider</label>
        <input
          type="text"
          name="insuranceProvider"
          value={form.insuranceProvider}
          onChange={handleFieldChange}
          placeholder="e.g., Star Health Insurance"
        />
      </div>

      <div className="form-group">
        <label>Insurance Policy Number</label>
        <input
          type="text"
          name="insurancePolicyNumber"
          value={form.insurancePolicyNumber}
          onChange={handleFieldChange}
          placeholder="e.g., STAR-884920"
        />
      </div>
    </div>
  );
}
