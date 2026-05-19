using AutoMapper;
using MagicCarpetContracts.DataModels;
using MagicCarpetContracts.Exceptions;
using MagicCarpetContracts.StoragesContracts;
using MagicCarpetDatabase.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MagicCarpetDatabase.Implementations;

public class SuppliesStorageContract : ISuppliesStorageContract
{
    private readonly MagicCarpetDbContext _dbContext;
    private readonly Mapper _mapper;

    public SuppliesStorageContract(MagicCarpetDbContext dbContext)
    {
        _dbContext = dbContext;
        var config = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<Supplies, SuppliesDataModel>()
       .ConstructUsing(src => new SuppliesDataModel(
           src.Id,
           src.Type,
           src.ProductuionDate,
           src.Count,
           _mapper.Map<List<TourSuppliesDataModel>>(src.Tours)
       ));

            cfg.CreateMap<SuppliesDataModel, Supplies>();
            cfg.CreateMap<TourSuppliesDataModel, TourSupplies>().ReverseMap();
        });
        _mapper = new Mapper(config);
    }

    public List<SuppliesDataModel> GetList(DateTime? startDate = null)
    {
        try
        {
            return [.. _dbContext.Supplieses.Select(x => _mapper.Map<SuppliesDataModel>(x))];
        }
        catch (Exception ex)
        {
            _dbContext.ChangeTracker.Clear();
            throw new StorageException(ex);
        }
    }

    public SuppliesDataModel GetElementById(string id)
    {
        try
        {
            return _mapper.Map<SuppliesDataModel>(GetSuppliesById(id));
        }
        catch (Exception ex)
        {
            _dbContext.ChangeTracker.Clear();
            throw new StorageException(ex);
        }
    }

    public void AddElement(SuppliesDataModel suppliesDataModel)
    {
        try
        {
            _dbContext.Supplieses.Add(_mapper.Map<Supplies>(suppliesDataModel));
            _dbContext.SaveChanges();
        }
        catch (Exception ex)
        {
            _dbContext.ChangeTracker.Clear();
            throw new StorageException(ex);
        }
    }

    public void UpdElement(SuppliesDataModel suppliesDataModel)
    {
        try
        {
            var element = GetSuppliesById(suppliesDataModel.Id) ?? throw new ElementNotFoundException(suppliesDataModel.Id);
            _dbContext.Supplieses.Update(_mapper.Map(suppliesDataModel, element));
            _dbContext.SaveChanges();
        }
        catch (ElementNotFoundException)
        {
            _dbContext.ChangeTracker.Clear();
            throw;
        }
        catch (Exception ex)
        {
            _dbContext.ChangeTracker.Clear();
            throw new StorageException(ex);
        }
    }

    private Supplies? GetSuppliesById(string id) => _dbContext.Supplieses.FirstOrDefault(x => x.Id == id);
}