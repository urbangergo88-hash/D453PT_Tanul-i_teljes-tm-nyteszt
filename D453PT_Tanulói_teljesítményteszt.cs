using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using StudentPerformanceApp.Models;
using StudentPerformanceApp.Services;

namespace StudentPerformanceApp.Tests
{
    [TestClass]
    public class StudentPerformanceTests
    {
        private readonly StudentPerformanceEvaluator _performanceEvaluator = new StudentPerformanceEvaluator();
        private readonly ScholarshipEvaluator _scholarshipEvaluator = new ScholarshipEvaluator();

        [TestMethod]
        public void CalculateWeightedAverage_WithValidRecords_ReturnsWeightedAverage()
        {
            var records = new List<CourseRecord>
            {
                new CourseRecord { Grade = 5, Credit = 4 },
                new CourseRecord { Grade = 3, Credit = 2 }
            };

            double result = _performanceEvaluator.CalculateWeightedAverage(records);

            Assert.AreEqual(4.333333333333333, result, 0.0001);
        }

        [TestMethod]
        public void CalculateWeightedAverage_WithMinimumValidGradeAndCredit_ReturnsOne()
        {
            var records = new List<CourseRecord>
            {
                new CourseRecord { Grade = 1, Credit = 1 }
            };

            double result = _performanceEvaluator.CalculateWeightedAverage(records);

            Assert.AreEqual(1.0, result, 0.0001);
        }

        [TestMethod]
        public void CalculateWeightedAverage_WithMaximumValidGrade_ReturnsFive()
        {
            var records = new List<CourseRecord>
            {
                new CourseRecord { Grade = 5, Credit = 3 }
            };

            double result = _performanceEvaluator.CalculateWeightedAverage(records);

            Assert.AreEqual(5.0, result, 0.0001);
        }

        [TestMethod]
        public void CalculateWeightedAverage_WithNullList_ThrowsArgumentNullException()
        {
            Assert.ThrowsException<ArgumentNullException>(() =>
                _performanceEvaluator.CalculateWeightedAverage(null));
        }

        [TestMethod]
        public void CalculateWeightedAverage_WithEmptyList_ThrowsArgumentException()
        {
            var records = new List<CourseRecord>();

            Assert.ThrowsException<ArgumentException>(() =>
                _performanceEvaluator.CalculateWeightedAverage(records));
        }

        [TestMethod]
        public void CalculateWeightedAverage_WithGradeBelowMinimum_ThrowsArgumentException()
        {
            var records = new List<CourseRecord>
            {
                new CourseRecord { Grade = 0, Credit = 3 }
            };

            Assert.ThrowsException<ArgumentException>(() =>
                _performanceEvaluator.CalculateWeightedAverage(records));
        }

        [TestMethod]
        public void CalculateWeightedAverage_WithGradeAboveMaximum_ThrowsArgumentException()
        {
            var records = new List<CourseRecord>
            {
                new CourseRecord { Grade = 6, Credit = 3 }
            };

            Assert.ThrowsException<ArgumentException>(() =>
                _performanceEvaluator.CalculateWeightedAverage(records));
        }

        [TestMethod]
        public void CalculateWeightedAverage_WithZeroCredit_ThrowsArgumentException()
        {
            var records = new List<CourseRecord>
            {
                new CourseRecord { Grade = 4, Credit = 0 }
            };

            Assert.ThrowsException<ArgumentException>(() =>
                _performanceEvaluator.CalculateWeightedAverage(records));
        }

        [TestMethod]
        public void CalculateWeightedAverage_WithNegativeCredit_ThrowsArgumentException()
        {
            var records = new List<CourseRecord>
            {
                new CourseRecord { Grade = 4, Credit = -1 }
            };

            Assert.ThrowsException<ArgumentException>(() =>
                _performanceEvaluator.CalculateWeightedAverage(records));
        }

        [DataTestMethod]
        [DataRow(2.0, "Elégtelen")]
        [DataRow(2.01, "Közepes")]
        [DataRow(3.5, "Közepes")]
        [DataRow(3.51, "Jó")]
        [DataRow(4.5, "Jó")]
        [DataRow(4.51, "Kiváló")]
        public void DetermineClassification_WithBoundaryAverages_ReturnsExpectedClassification(
            double average,
            string expected)
        {
            string result = _performanceEvaluator.DetermineClassification(average);

            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        public void IsEligible_WithAverageFourAndNoFailedSubjects_ReturnsTrue()
        {
            bool result = _scholarshipEvaluator.IsEligible(4.0, 0);

            Assert.IsTrue(result);
        }

        [TestMethod]
        public void IsEligible_WithAverageBelowFourAndNoFailedSubjects_ReturnsFalse()
        {
            bool result = _scholarshipEvaluator.IsEligible(3.99, 0);

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void IsEligible_WithAverageAboveFourButFailedSubject_ReturnsFalse()
        {
            bool result = _scholarshipEvaluator.IsEligible(4.5, 1);

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void IsEligible_WithAverageBelowMinimum_ThrowsArgumentException()
        {
            Assert.ThrowsException<ArgumentException>(() =>
                _scholarshipEvaluator.IsEligible(0.99, 0));
        }

        [TestMethod]
        public void IsEligible_WithAverageAboveMaximum_ThrowsArgumentException()
        {
            Assert.ThrowsException<ArgumentException>(() =>
                _scholarshipEvaluator.IsEligible(5.01, 0));
        }

        [TestMethod]
        public void IsEligible_WithNegativeFailedSubjects_ThrowsArgumentException()
        {
            Assert.ThrowsException<ArgumentException>(() =>
                _scholarshipEvaluator.IsEligible(4.0, -1));
        }
    }
}
