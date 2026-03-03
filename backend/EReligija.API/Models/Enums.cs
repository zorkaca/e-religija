namespace EReligija.API.Models;

public enum UserRole
{
    User = 0,
    Clergy = 1,
    Admin = 2
}

public enum AppointmentStatus
{
    Pending = 0,
    Approved = 1,
    Rejected = 2
}

public enum ReligiousObjectType
{
    OrthodoxChurch = 0,
    CatholicChurch = 1,
    Monastery = 2,
    Mosque = 3,
    Mesdzhid = 4,
    Parish = 5
}
