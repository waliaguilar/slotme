using FluentValidation;
using SlotMe.API.Models.DTOs;

namespace SlotMe.API.Validators
{
    public class CreateAppointmentDtoValidator : AbstractValidator<CreateAppointmentDto>
    {
        public CreateAppointmentDtoValidator()
        {
            RuleFor(x => x.PatientId)
                .NotEmpty().WithMessage("Patient ID is required.")
                .Length(24).WithMessage("Patient ID must be a valid ObjectId (24 characters).");

            RuleFor(x => x.DateTime)
                .NotEmpty().WithMessage("Appointment date and time is required.")
                .GreaterThan(DateTime.UtcNow.AddHours(1)).WithMessage("Appointments must be booked at least 1 hour in advance.")
                .LessThan(DateTime.UtcNow.AddDays(30)).WithMessage("Appointments cannot be booked more than 30 days in advance.");

            RuleFor(x => x.Duration)
                .GreaterThan(0).WithMessage("Duration must be greater than 0.")
                .LessThanOrEqualTo(120).WithMessage("Duration cannot exceed 120 minutes.");

            RuleFor(x => x.Notes)
                .MaximumLength(500).WithMessage("Notes cannot exceed 500 characters.");

            RuleFor(x => x.DateTime)
                .Must(BeWeekday).WithMessage("Appointments can only be scheduled on weekdays (Monday-Friday).");

            RuleFor(x => x.DateTime)
                .Must(BeWithinClinicHours).WithMessage("Appointments must be scheduled between 9:00 AM and 5:00 PM.");
        }

        private bool BeWeekday(DateTime dateTime)
        {
            return dateTime.DayOfWeek != DayOfWeek.Saturday && dateTime.DayOfWeek != DayOfWeek.Sunday;
        }

        private bool BeWithinClinicHours(DateTime dateTime)
        {
            var time = dateTime.TimeOfDay;
            var openTime = new TimeSpan(9, 0, 0);
            var closeTime = new TimeSpan(17, 0, 0);
            return time >= openTime && time < closeTime;
        }
    }
}
