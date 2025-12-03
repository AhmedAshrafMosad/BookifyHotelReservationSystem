using System;
using System.Collections.Generic;

namespace Bookify.Core.DTOs
{
    public class PaymentSummaryDto
    {
        // Basic Summary
        public decimal TotalRevenue { get; set; }
        public decimal AverageTransactionAmount { get; set; }
        public decimal MinTransactionAmount { get; set; }
        public decimal MaxTransactionAmount { get; set; }

        // Payment Counts
        public int TotalTransactions { get; set; }
        public int SuccessfulPayments { get; set; }
        public int FailedPayments { get; set; }
        public int PendingPayments { get; set; }
        public int RefundedPayments { get; set; }

        // Payment Method Statistics
        public List<PaymentMethodStat> PaymentMethodStats { get; set; } = new();

        // Status Statistics
        public List<PaymentStatusStat> PaymentStatusStats { get; set; } = new();

        // Daily/Monthly Trends
        public List<RevenueTrend> RevenueTrends { get; set; } = new();

        // Top Transactions
        public List<PaymentDto> TopTransactions { get; set; } = new();

        // Date Range
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string PeriodLabel { get; set; } = string.Empty;

        // Previous Period Comparison
        public decimal PreviousPeriodRevenue { get; set; }
        public int PreviousPeriodTransactions { get; set; }

        // Calculated Properties
        public decimal RevenueGrowthPercentage => PreviousPeriodRevenue > 0
            ? Math.Round(((TotalRevenue - PreviousPeriodRevenue) / PreviousPeriodRevenue * 100), 2)
            : (TotalRevenue > 0 ? 100 : 0);

        public decimal TransactionGrowthPercentage => PreviousPeriodTransactions > 0
            ? Math.Round(((TotalTransactions - PreviousPeriodTransactions) / (decimal)PreviousPeriodTransactions * 100), 2)
            : (TotalTransactions > 0 ? 100 : 0);

        public decimal SuccessRate => TotalTransactions > 0
            ? Math.Round((SuccessfulPayments / (decimal)TotalTransactions * 100), 2)
            : 0;

        public decimal FailureRate => TotalTransactions > 0
            ? Math.Round((FailedPayments / (decimal)TotalTransactions * 100), 2)
            : 0;

        public decimal PendingRate => TotalTransactions > 0
            ? Math.Round((PendingPayments / (decimal)TotalTransactions * 100), 2)
            : 0;

        public decimal RefundRate => TotalTransactions > 0
            ? Math.Round((RefundedPayments / (decimal)TotalTransactions * 100), 2)
            : 0;

        // Currency Statistics
        public string PrimaryCurrency { get; set; } = "USD";
        public Dictionary<string, decimal> RevenueByCurrency { get; set; } = new();
    }

    // Supporting DTOs
    public class PaymentMethodStat
    {
        public string PaymentMethod { get; set; } = string.Empty;
        public int Count { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal Percentage { get; set; }
        public int SuccessCount { get; set; }
        public int FailureCount { get; set; }

        public decimal SuccessRate => Count > 0
            ? Math.Round((SuccessCount / (decimal)Count * 100), 2)
            : 0;

        public decimal AverageAmount => Count > 0
            ? Math.Round(TotalAmount / Count, 2)
            : 0;
    }

    public class PaymentStatusStat
    {
        public string Status { get; set; } = string.Empty;
        public int Count { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal Percentage { get; set; }
        public List<string> StatusColors { get; set; } = new();
    }

    public class RevenueTrend
    {
        public string PeriodLabel { get; set; } = string.Empty; // "2023-12", "Dec 15", etc.
        public DateTime PeriodDate { get; set; }
        public decimal Revenue { get; set; }
        public int TransactionCount { get; set; }
        public decimal AverageAmount => TransactionCount > 0
            ? Math.Round(Revenue / TransactionCount, 2)
            : 0;
    }

    // Extension method for building summary
    public static class PaymentSummaryExtensions
    {
        public static PaymentSummaryDto ToSummaryDto(this List<PaymentDto> payments,
            DateTime startDate,
            DateTime endDate,
            string periodLabel = "",
            List<PaymentDto> previousPeriodPayments = null)
        {
            var summary = new PaymentSummaryDto
            {
                StartDate = startDate,
                EndDate = endDate,
                PeriodLabel = periodLabel,
                TotalTransactions = payments.Count,
                SuccessfulPayments = payments.Count(p => p.PaymentStatus == "Completed" || p.PaymentStatus == "Succeeded"),
                FailedPayments = payments.Count(p => p.PaymentStatus == "Failed" || p.PaymentStatus == "Declined"),
                PendingPayments = payments.Count(p => p.PaymentStatus == "Pending" || p.PaymentStatus == "Processing"),
                RefundedPayments = payments.Count(p => p.PaymentStatus == "Refunded"),
                TotalRevenue = payments
                    .Where(p => p.PaymentStatus == "Completed" || p.PaymentStatus == "Succeeded")
                    .Sum(p => p.Amount),
                MinTransactionAmount = payments.Any() ? payments.Min(p => p.Amount) : 0,
                MaxTransactionAmount = payments.Any() ? payments.Max(p => p.Amount) : 0
            };

            // Calculate average transaction amount
            var completedPayments = payments
                .Where(p => p.PaymentStatus == "Completed" || p.PaymentStatus == "Succeeded")
                .ToList();

            summary.AverageTransactionAmount = completedPayments.Any()
                ? Math.Round(completedPayments.Average(p => p.Amount), 2)
                : 0;

            // Build payment method statistics
            var methodGroups = payments
                .GroupBy(p => p.PaymentMethod)
                .Select(g => new PaymentMethodStat
                {
                    PaymentMethod = g.Key,
                    Count = g.Count(),
                    TotalAmount = g.Where(p => p.PaymentStatus == "Completed" || p.PaymentStatus == "Succeeded")
                                 .Sum(p => p.Amount),
                    SuccessCount = g.Count(p => p.PaymentStatus == "Completed" || p.PaymentStatus == "Succeeded"),
                    FailureCount = g.Count(p => p.PaymentStatus == "Failed" || p.PaymentStatus == "Declined")
                })
                .ToList();

            // Calculate percentages for payment methods
            foreach (var method in methodGroups)
            {
                method.Percentage = summary.TotalTransactions > 0
                    ? Math.Round((method.Count / (decimal)summary.TotalTransactions * 100), 2)
                    : 0;
            }

            summary.PaymentMethodStats = methodGroups;

            // Build payment status statistics
            var statusGroups = payments
                .GroupBy(p => p.PaymentStatus)
                .Select(g => new PaymentStatusStat
                {
                    Status = g.Key,
                    Count = g.Count(),
                    TotalAmount = g.Sum(p => p.Amount),
                    StatusColors = GetStatusColors(g.Key)
                })
                .ToList();

            // Calculate percentages for statuses
            foreach (var status in statusGroups)
            {
                status.Percentage = summary.TotalTransactions > 0
                    ? Math.Round((status.Count / (decimal)summary.TotalTransactions * 100), 2)
                    : 0;
            }

            summary.PaymentStatusStats = statusGroups;

            // Build revenue trends (daily for the period)
            summary.RevenueTrends = BuildDailyTrends(payments, startDate, endDate);

            // Get top 10 transactions by amount
            summary.TopTransactions = payments
                .OrderByDescending(p => p.Amount)
                .Take(10)
                .ToList();

            // Currency statistics
            summary.RevenueByCurrency = payments
                .Where(p => p.PaymentStatus == "Completed" || p.PaymentStatus == "Succeeded")
                .GroupBy(p => p.Currency)
                .ToDictionary(g => g.Key, g => g.Sum(p => p.Amount));

            summary.PrimaryCurrency = summary.RevenueByCurrency
                .OrderByDescending(kv => kv.Value)
                .FirstOrDefault()
                .Key ?? "USD";

            // Previous period comparison
            if (previousPeriodPayments != null)
            {
                summary.PreviousPeriodRevenue = previousPeriodPayments
                    .Where(p => p.PaymentStatus == "Completed" || p.PaymentStatus == "Succeeded")
                    .Sum(p => p.Amount);
                summary.PreviousPeriodTransactions = previousPeriodPayments.Count;
            }

            return summary;
        }

        private static List<RevenueTrend> BuildDailyTrends(List<PaymentDto> payments, DateTime startDate, DateTime endDate)
        {
            var trends = new List<RevenueTrend>();
            var date = startDate.Date;

            while (date <= endDate.Date)
            {
                var dailyPayments = payments
                    .Where(p => p.PaymentDate.Date == date)
                    .ToList();

                trends.Add(new RevenueTrend
                {
                    PeriodLabel = date.ToString("MMM dd"),
                    PeriodDate = date,
                    Revenue = dailyPayments
                        .Where(p => p.PaymentStatus == "Completed" || p.PaymentStatus == "Succeeded")
                        .Sum(p => p.Amount),
                    TransactionCount = dailyPayments.Count
                });

                date = date.AddDays(1);
            }

            return trends;
        }

        private static List<string> GetStatusColors(string status)
        {
            return status.ToLower() switch
            {
                "completed" or "succeeded" => new List<string> { "#1cc88a", "#17a673" },
                "pending" or "processing" => new List<string> { "#f6c23e", "#e0a800" },
                "failed" or "declined" => new List<string> { "#e74a3b", "#d62c1a" },
                "refunded" => new List<string> { "#36b9cc", "#2c9faf" },
                _ => new List<string> { "#858796", "#6e707e" }
            };
        }
    }

    // Request DTO for getting summary
    public class PaymentSummaryRequestDto
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string PeriodType { get; set; } = "month"; // day, week, month, quarter, year, custom
        public bool IncludeComparison { get; set; } = true;
        public string GroupBy { get; set; } = "day"; // day, week, month
    }
}