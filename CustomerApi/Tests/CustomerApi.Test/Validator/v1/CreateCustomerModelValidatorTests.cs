using CustomerApi.Models.v1;
using CustomerApi.Validators.v1;
using FluentValidation.TestHelper;
using Xunit;

namespace CustomerApi.Test.Validator.v1
{
    public class CreateCustomerModelValidatorTests
    {
        private readonly CreateCustomerModelValidator _testee;

        public CreateCustomerModelValidatorTests()
        {
            _testee = new CreateCustomerModelValidator();
        }

        [Theory]
        [InlineData("")]
        [InlineData(null)]
        [InlineData("a")]
        public void FirstName_WhenShorterThanTwoCharacter_ShouldHaveValidationError(string firstName)
        {
            _testee.TestValidate(new CreateCustomerModel { FirstName = firstName }).ShouldHaveValidationErrorFor(x => x.FirstName).WithErrorMessage("The first name must be at least 2 character long");
        }

        [Theory]
        [InlineData("")]
        [InlineData(null)]
        [InlineData("a")]
        public void LastName_WhenShorterThanTwoCharacter_ShouldHaveValidationError(string lastName)
        {
            _testee.TestValidate(new CreateCustomerModel { LastName = lastName }).ShouldHaveValidationErrorFor(x => x.LastName).WithErrorMessage("The last name must be at least 2 character long");
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(151)]
        public void Age_WhenNegativeOrGreaterThan150_ShouldHaveValidationError(int age)
        {
            _testee.TestValidate(new CreateCustomerModel { Age = age }).ShouldHaveValidationErrorFor(x => x.Age).WithErrorMessage("The minimum age is 0 and the maximum age is 150 years");
        }

        [Theory]
        [MemberData(nameof(BirthdayTestData.InvalidTestData), MemberType = typeof(BirthdayTestData))]
        public void Birthday_WhenLongerAgoThan150YearsOrInTheFutureOrNull_ShouldHaveValidationError(DateTime birthday)
        {
            _testee.TestValidate(new CreateCustomerModel { Birthday = birthday }).ShouldHaveValidationErrorFor(x => x.Birthday)
                .WithErrorMessage("The birthday must not be longer ago than 150 years and can not be in the future");
        }


        [Theory]
        [MemberData(nameof(BirthdayTestData.ValidTestData), MemberType = typeof(BirthdayTestData))]
        public void Birthday_WhenBetween0And150_ShouldNotHaveValidationError(DateTime birthday)
        {
            _testee.TestValidate(new CreateCustomerModel { Birthday = birthday }).ShouldNotHaveValidationErrorFor(x => x.Birthday);
        }

        [Theory]
        [InlineData(150)]
        [InlineData(0)]
        public void Age_WhenBetween0And150_ShouldNotHaveValidationError(int age)
        {
            _testee.TestValidate(new CreateCustomerModel { Age = age }).ShouldNotHaveValidationErrorFor(x => x.Age);
        }

        [Fact]
        public void FirstName_WhenLongerThanTwoCharacter_ShouldNotHaveValidationError()
        {
            _testee.TestValidate(new CreateCustomerModel { FirstName = "Ab" }).ShouldNotHaveValidationErrorFor(x => x.FirstName);
        }

        [Fact]
        public void LastName_WhenLongerThanTwoCharacter_ShouldNotHaveValidationError()
        {
            _testee.TestValidate(new CreateCustomerModel { LastName = "Ab" }).ShouldNotHaveValidationErrorFor(x => x.LastName);
        }
    }
}
