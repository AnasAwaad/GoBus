using AutoMapper;
using Domain.Contracts;
using Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Logging;
using Services.Abstractions;

namespace Services;
public class ServiceManager(IUnitOfWork unitOfWork,IMapper mapper,IJwtProvider jwtProvider,IHttpContextAccessor httpContextAccessor,UserManager<ApplicationUser> userManager,SignInManager<ApplicationUser> signInManager,IEmailSender emailSender) : IServiceManager
{
    public readonly Lazy<IBusService> _lazyBusService = new(()=> new BusService(unitOfWork,mapper));
    public readonly Lazy<IAuthService> _lazyAuthService = new(()=> new AuthService(userManager,signInManager,jwtProvider, mapper,httpContextAccessor,emailSender));
    public IBusService BusService => _lazyBusService.Value;
    public IAuthService AuthService => _lazyAuthService.Value;
}
