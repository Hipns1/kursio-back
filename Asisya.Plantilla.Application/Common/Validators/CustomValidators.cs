using Asisya.Plantilla.Application.Common.Patterns;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Asisya.Plantilla.Application.Common.Validators
{
    public static class CustomValidators
    {
        public static IRuleBuilderOptions<T, string> MustMatchRegex<T>(
            this IRuleBuilder<T, string> ruleBuilder,
            Regex regex,
            string errorMessage)
        {
            return ruleBuilder.Must(value => string.IsNullOrEmpty(value) || regex.IsMatch(value))
                .WithMessage(errorMessage);
        }

        public static IRuleBuilderOptions<T, string> MustBeValidEmail<T>(
            this IRuleBuilder<T, string> ruleBuilder)
        {
            return ruleBuilder.MustMatchRegex(RegexPatterns.Email, ValidationMessages.EmailInvalid);
        }

        public static IRuleBuilderOptions<T, string> MustBeValidPhone<T>(
            this IRuleBuilder<T, string> ruleBuilder)
        {
            return ruleBuilder.MustMatchRegex(RegexPatterns.ColombianMobilePhone, ValidationMessages.PhoneInvalid);
        }

        public static IRuleBuilderOptions<T, string> MustBeValidCedula<T>(
            this IRuleBuilder<T, string> ruleBuilder)
        {
            return ruleBuilder.MustMatchRegex(RegexPatterns.ColombianIdCard, ValidationMessages.CedulaInvalid);
        }

        public static IRuleBuilderOptions<T, string> MustBeValidName<T>(
            this IRuleBuilder<T, string> ruleBuilder)
        {
            return ruleBuilder.MustMatchRegex(RegexPatterns.PersonName, ValidationMessages.NameInvalid);
        }

        public static IRuleBuilderOptions<T, string> MustBeSecurePassword<T>(
            this IRuleBuilder<T, string> ruleBuilder)
        {
            return ruleBuilder.MustMatchRegex(RegexPatterns.SecurePassword, ValidationMessages.PasswordWeak);
        }

        public static IRuleBuilderOptions<T, int> MustBeValidId<T>(
            this IRuleBuilder<T, int> ruleBuilder)
        {
            return ruleBuilder.GreaterThan(0).WithMessage(ValidationMessages.IdInvalid);
        }
    }

}
