using Microsoft.EntityFrameworkCore;
using Phoenix.Data.Repositories;
using Phoenix.Entities;
using System.Data;

namespace Phoenix.OnlineShop.Services
{
    public class VerificationService : IVerificationService
    {
        public bool IsWithinTimeLimit(DateTime verifyCodeTime, DateTime? forgetPasswordCodeTime)
        {
            var now = DateTime.Now;

            return now.AddMinutes(30) > verifyCodeTime && now.AddMinutes(30) > forgetPasswordCodeTime;
        }

        public bool IsValidVerifyCodeTime(DateTime verifyCodeTime,int addMinutes)
        {
            var now = DateTime.Now;
            return verifyCodeTime <= now && now <= verifyCodeTime.AddMinutes(addMinutes);
        }

        public bool IsCounterCodeLimit(User user)
        {
            return user.CounterCode > 5;
        }
    
    }
}
