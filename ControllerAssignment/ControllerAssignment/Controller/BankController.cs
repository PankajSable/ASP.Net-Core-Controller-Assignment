using ControllerAssignment.Model;
using Microsoft.AspNetCore.Mvc;

namespace ControllerAssignment.Controllers      
{
    public class BankController : Controller
    {

        
        [Route("/")]
        public ContentResult Index()    
        {
            
            return Content("Welcome to the Best Bank", "text/plain");
        }

        [Route("/account-details")]
        public JsonResult GetAccountDetails()
        {
            var accountDetails = new AccountDetails
            {
                AccountNumber = 1001,
                AccountHolderName = "John Doe",
                CurrentBalance = 5000
            };
            return Json(accountDetails);
        }

        [Route("/account-statement")]
        public IActionResult GetAccountStatement()
        {
           
            return File("sample.pdf","application/pdf");
        }

        [Route("/get-current-balance/{accountNumber}")]
        public IActionResult GetAccountBalance()
        {
            object accountNumberObj;
            var accountDetails = new AccountDetails
            {
                AccountNumber = 1001,
                AccountHolderName = "John Doe",
                CurrentBalance = 5000
            };
            if (HttpContext.Request.RouteValues.TryGetValue("accountNumber", out accountNumberObj) && accountNumberObj is string accountNumber)
            {
                if (string.IsNullOrEmpty(accountNumber))
                {
                    return NotFound("Account Number should be supplied");
                }
                // In a real application this would come from a database or service.
                if (int.TryParse(accountNumber, out int accountNumberInt))
                {
                    if (accountNumberInt == 1001)
                    {
                        
                        return Content(Convert.ToString(accountDetails.CurrentBalance));
                    }
                    else
                    {
                        return BadRequest("Account Number should be 1001");
                    }
                }
                

            }
            
             return NotFound("Account Number should be supplied");
            
            
            

            
        }
    }
}
