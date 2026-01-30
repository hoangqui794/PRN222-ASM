using System;
using EyewearShop.Repositories.NamTMH.DBContext;
using EyewearShop.Repositories.NamTMH.Basic;
using Eyeware.Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace EyewearShop.Repositories.NamTMH;

public class UserAccountRepository : GenericRepo<UserAccount>
{

    public UserAccountRepository(PRN222_EYEWEARSHOPContext context) : base(context)
    {
    }



    public async Task<UserAccount> GetUserAccountAsync(string userName, string password)
    {
        // login by username
        return await _context.UserAccounts.FirstOrDefaultAsync(account => 
        account.UserName == userName  
        && account.Password == password 
        && account.IsActive == true);

        //login by email

        //login by phonenumber

        //login by employeeCode
    }
}
