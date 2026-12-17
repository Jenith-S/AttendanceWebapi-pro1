using attendance.Domain.Enities;
using attendance.Domain.Enum;
using Attendance.Application.DTOs;
using AutoMapper;


namespace Attendance.Application.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // ---------- STAFF ----------
            CreateMap<StaffCreateDto, Staff>();
            CreateMap<StaffCreateDto, User>()
                .ForMember(d => d.Role, o => o.MapFrom(s => UserRole.Staff)); // always Staff
            CreateMap<StaffUpdateDto, Staff>();
            CreateMap<Staff, StaffDto>()
                .ForMember(d => d.Username, o => o.MapFrom(s => s.User.Username));

            // ---------- STUDENT ----------
            CreateMap<StudentCreateDto, Student>();
            CreateMap<StudentCreateDto, User>()
                .ForMember(d => d.Role, o => o.MapFrom(s => UserRole.Student)); // always Student
            CreateMap<StudentUpdateDto, Student>();
            CreateMap<Student, StudentDto>()
                .ForMember(d => d.Username, o => o.MapFrom(s => s.User.Username));

            // ---------- ATTENDANCE ----------
            IMappingExpression<AttendanceCreateDto, Attendance> mappingExpression = CreateMap<AttendanceCreateDto, Attendance>();
            CreateMap<Attendance, AttendanceDto>()
                .ForMember(d => d.Status, o => o.MapFrom(s => s.IsPresent ? "Present" : "Absent"));
            // StudentName is filled automatically: Student.Name  ->  StudentName

            // ---------- MARKS ----------
            CreateMap<MarkCreateDto, Mark>();
            CreateMap<Mark, MarkDto>()
                .ForMember(d => d.Percentage, o => o.MapFrom(s =>
                    s.MaxMarks == 0 ? 0 : Math.Round((double)s.MarksObtained * 100 / s.MaxMarks, 2)));

            // ---------- FEES ----------
            CreateMap<FeeCreateDto, Fee>();
            CreateMap<Fee, FeeDto>()
                .ForMember(d => d.BalanceAmount, o => o.MapFrom(s => s.TotalAmount - s.PaidAmount))
                .ForMember(d => d.IsPaid, o => o.MapFrom(s => s.PaidAmount >= s.TotalAmount));

            // ---------- STUDENT FULL DETAILS ----------
            CreateMap<Student, StudentFullDetailsDto>()
                .ForMember(d => d.Username, o => o.MapFrom(s => s.User.Username))
                .ForMember(d => d.AttendancePercentage, o => o.MapFrom(s =>
                    s.Attendances.Count == 0
                        ? 0
                        : Math.Round(s.Attendances.Count(a => a.IsPresent) * 100.0 / s.Attendances.Count, 2)));
            // Attendances, Marks, Fees lists map automatically using the maps above
        }
    }
}