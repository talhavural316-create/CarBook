using CarBook.Domain.Entities;
using System.Collections.Generic;

namespace CarBook.Application.Interfaces.CarFeatureInterfaces
{
    public interface ICarFeatureRepository
    {
        List<CarFeature> GetCarFeaturesByCarId(int carId);
        List<CarFeature> GetAvailableCarFeaturesByCarId(int carId);
        CarFeature? GetCarFeatureById(int id);
        bool CarFeatureExists(int carId, int featureId);
        void CreateCarFeature(CarFeature carFeature);
        void UpdateCarFeature(CarFeature carFeature);
        void RemoveCarFeature(CarFeature carFeature);
    }
}
