using AutoMapper;
using Domain.Entities;
using Shared.DTOs.Bus;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.MappingProfiles;
public class BusProfile : Profile
{
    public BusProfile()
    {
        CreateMap<Bus,BusDto>()
            .ReverseMap();
    }
}
