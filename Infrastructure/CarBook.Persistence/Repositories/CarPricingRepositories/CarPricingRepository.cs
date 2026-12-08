using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using CarBook.Application.Interfaces.CarPricingInterfaces;
using CarBook.Application.Features.Mediator.Results.CarPricingResults;
using CarBook.Domain.Entities;
using CarBook.Persistence.Context;

namespace CarBook.Persistence.Repositories.CarPricingRepositories
{
    public class CarPricingRepository : ICarPricingRepository
    {
        private readonly CarBookContext _context;

        public CarPricingRepository(CarBookContext context)
        {
            _context = context;
        }

        public List<CarPricing> GetCarPricingWithCars()
        {
            var values = _context.CarPricings
                .Include(x => x.Car)
                .ThenInclude(y => y.Brand)
                .Include(x => x.Pricing)
                .Where(z => z.PricingId == 3)
                .ToList();
            return values;
        }

        public List<GetCarPricingWithTimePeriodQueryResult> GetCarPricingWithTimePeriod()
        {
            var values = new List<GetCarPricingWithTimePeriodQueryResult>();

            using (var command = _context.Database.GetDbConnection().CreateCommand())
            {
                command.CommandText = @"Select * From
                (
                    Select Model, PricingId, Amount 
                    From CarPricings
                    Inner Join Cars On Cars.CarId = CarPricings.CarId
                    Inner Join Brands On Brands.BrandId = Cars.BrandId
                ) As SourceTable
                Pivot
                (
                    Sum(Amount) For PricingId In ([3], [4], [9])
                ) As PivotTable;";

                command.CommandType = System.Data.CommandType.Text;
                _context.Database.OpenConnection();

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var item = new GetCarPricingWithTimePeriodQueryResult
                        {
                            Model = reader["Model"] != DBNull.Value ? reader["Model"].ToString() : "",
                            DailyAmount = reader["3"] != DBNull.Value ? Convert.ToDecimal(reader["3"]) : 0,
                            WeeklyAmount = reader["4"] != DBNull.Value ? Convert.ToDecimal(reader["4"]) : 0,
                            MonthlyAmount = reader["9"] != DBNull.Value ? Convert.ToDecimal(reader["9"]) : 0
                        };
                        values.Add(item);
                    }
                }
                _context.Database.CloseConnection();
            }

            return values;
        }
    }
}