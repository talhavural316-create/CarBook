using CarBook.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

using CarBook.Application.Features.Mediator.Results.CarPricingResults;

namespace CarBook.Application.Interfaces.CarPricingInterfaces
{
    public interface ICarPricingRepository
    {
        List<CarPricing> GetCarPricingWithCars();
        List<GetCarPricingWithTimePeriodQueryResult> GetCarPricingWithTimePeriod();
    }
}
