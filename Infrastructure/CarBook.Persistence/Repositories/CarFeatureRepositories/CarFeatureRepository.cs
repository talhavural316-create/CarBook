using CarBook.Application.Interfaces.CarFeatureInterfaces;
using CarBook.Domain.Entities;
using CarBook.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace CarBook.Persistence.Repositories.CarFeatureRepositories
{
    public class CarFeatureRepository : ICarFeatureRepository
    {
        private readonly CarBookContext _context;

        public CarFeatureRepository(CarBookContext context)
        {
            _context = context;
        }

        public List<CarFeature> GetCarFeaturesByCarId(int carId)
        {
            return _context.CarFeatures
                .Include(x => x.Feature)
                .Where(x => x.CarId == carId)
                .ToList();
        }

        public List<CarFeature> GetAvailableCarFeaturesByCarId(int carId)
        {
            return _context.CarFeatures
                .Include(x => x.Feature)
                .Where(x => x.CarId == carId && x.Available)
                .ToList();
        }

        public CarFeature? GetCarFeatureById(int id)
        {
            return _context.CarFeatures
                .Include(x => x.Feature)
                .FirstOrDefault(x => x.CarFeatureId == id);
        }

        public bool CarFeatureExists(int carId, int featureId)
        {
            return _context.CarFeatures.Any(x => x.CarId == carId && x.FeatureId == featureId);
        }

        public void CreateCarFeature(CarFeature carFeature)
        {
            _context.CarFeatures.Add(carFeature);
            _context.SaveChanges();
        }

        public void UpdateCarFeature(CarFeature carFeature)
        {
            _context.CarFeatures.Update(carFeature);
            _context.SaveChanges();
        }

        public void RemoveCarFeature(CarFeature carFeature)
        {
            _context.CarFeatures.Remove(carFeature);
            _context.SaveChanges();
        }
    }
}
