using InvestmentAnalysisLibrary.Datatypes;

namespace InvestmentAnalysisLibrary;

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using OfficeOpenXml;
using OfficeOpenXml.Style;

public class ExcelGenerator
{
    public static byte[] GenerateExcelFile(Dictionary<string, ResultStatistics> resultStatistics, bool testForLongTermGrowth, bool testForTimeToReachGoal, bool testForDips, bool testForRetirement)
    {
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial; // Set the license context

        using (var package = new ExcelPackage())
        {
            var worksheet = package.Workbook.Worksheets.Add("Result Statistics");

            // Create Header
            int column = 1;
            worksheet.Cells[1, column++].Value = "Strategy Name";

            if (testForLongTermGrowth)
            {
                worksheet.Cells[1, column++].Value = "Median Long Term Growth";
                worksheet.Cells[1, column++].Value = "Mean Long Term Growth";
                worksheet.Cells[1, column++].Value = "Geometric Mean Long Term Growth";
                worksheet.Cells[1, column++].Value = "Probability Of Reaching Long Term Goal";

                for (int i = 1; i <= 9; i++)
                {
                    worksheet.Cells[1, column++].Value = $"{i}th Decile Long Term Growth";
                }

                worksheet.Cells[1, column++].Value = "STDV Long Term Growth";
            }

            if (testForTimeToReachGoal)
            {
                worksheet.Cells[1, column++].Value = "Median Time To Reach Goal";
                worksheet.Cells[1, column++].Value = "Mean Time To Reach Goal";
                worksheet.Cells[1, column++].Value = "Geometric Mean Time To Reach Goal";
                worksheet.Cells[1, column++].Value = "Probability Of Reaching Time Goal";

                for (int i = 1; i <= 9; i++)
                {
                    worksheet.Cells[1, column++].Value = $"{i}th Decile Time To Reach Goal";
                }

                worksheet.Cells[1, column++].Value = "STDV Time To Reach Goal";
            }

            if (testForDips)
            {
                worksheet.Cells[1, column++].Value = "Mean Number Of 50% Drops";
                worksheet.Cells[1, column++].Value = "Mean Number Of 75% Drops";
            }

            if (testForRetirement)
            {
                worksheet.Cells[1, column++].Value = "Risk Of Ruin In Retirement";
                worksheet.Cells[1, column++].Value = "Mean Retirement Result";
            }

            // Fill Data
            int row = 2;
            foreach (var strategy in resultStatistics)
            {
                column = 1;
                worksheet.Cells[row, column++].Value = strategy.Key;

                if (testForLongTermGrowth)
                {
                    worksheet.Cells[row, column++].Value = strategy.Value.MedianLongTermResult;
                    worksheet.Cells[row, column++].Value = strategy.Value.MeanLongTermResult;
                    worksheet.Cells[row, column++].Value = strategy.Value.GeometricMeanLongTermResult;
                    worksheet.Cells[row, column++].Value = strategy.Value.FractionOfSuccessInReachingMoneyGoal;

                    for (int i = 0; i < 9; i++)
                    {
                        worksheet.Cells[row, column++].Value = strategy.Value.DecilesLongTermResult[i];
                    }

                    worksheet.Cells[row, column++].Value = strategy.Value.StandardDeviationLongTermResult;
                }

                if (testForTimeToReachGoal)
                {
                    worksheet.Cells[row, column++].Value = strategy.Value.MedianTimeToReachGoal;
                    worksheet.Cells[row, column++].Value = strategy.Value.MeanTimeToReachGoal;
                    worksheet.Cells[row, column++].Value = strategy.Value.GeometricMeanTimeToReachGoal;
                    worksheet.Cells[row, column++].Value = strategy.Value.FractionOfSuccessInReachingTimeGoal;

                    for (int i = 0; i < 9; i++)
                    {
                        worksheet.Cells[row, column++].Value = strategy.Value.DecilesTimeToReachGoal[i];
                    }

                    worksheet.Cells[row, column++].Value = strategy.Value.StandardDeviationTimeToReachGoal;
                }

                if (testForDips)
                {
                    worksheet.Cells[row, column++].Value = strategy.Value.MeanNumberOf50PercentDrops;
                    worksheet.Cells[row, column++].Value = strategy.Value.MeanNumberOf75PercentDrops;
                }

                if (testForRetirement)
                {
                    worksheet.Cells[row, column++].Value = strategy.Value.RiskOfRuinInRetirement;
                    worksheet.Cells[row, column++].Value = strategy.Value.MeanRetirementResult;
                }

                row++;
            }

            // Auto-fit columns
            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            // Return as byte array
            return package.GetAsByteArray();
        }
    }
}
