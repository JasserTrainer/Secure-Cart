using Aspose.Email;
using Aspose.Email.Clients;
using Aspose.Email.Clients.Smtp;
using SecureCart.Helper;
using SecureCart.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace SecureCart.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ShieldPayContext _context;
        private readonly IWebHostEnvironment _env;
        public HomeController(ILogger<HomeController> logger, ShieldPayContext contea, IWebHostEnvironment webHostEnvironment)
        {
            _logger = logger;
            _context = contea;
            _env = webHostEnvironment;
        }

        public IActionResult Index()
        {
            ViewBag.Customers = _context.User.Count();
            ViewBag.Coupon = _context.Products.Count();
            ViewBag.Categorty = _context.Category.Count();
            ViewBag.Employee = _context.Testimonials.Count();
            //PaymentMethod payment = new PaymentMethod()
            //{
            //    Balance = 85858585,
            //    Code = 114,
            //    VisaNumber = AuthenticationHelper.Sha384("8965327487438004"),
            //    Expire = DateTime.Parse("2028-08-27"),
            //};
            //_context.Add(payment);
            //_context.SaveChanges();
            return View(_context.Category.ToList());
        }
        public IActionResult AboutUs()
        {
            var usersFeed = _context.Testimonials.Where(X=>X.IsAccepted==true).ToList();
            var usersInfo = _context.User.ToList();
            var innerJoin = from customer in usersInfo
                            join testimanal in usersFeed
                            on customer.UserId equals testimanal.UserId

                            select new UserTestimonials
                            {
                                customers = customer,
                                review = testimanal,

                            };
            return View(innerJoin);
        }
        public IActionResult ContactUs()
        {
            return View();
        }
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public IActionResult UserLogin(string usermail, string password)
        {
            string hash = AuthenticationHelper.Sha384(password);
            password = hash;
            var auth = _context.Login
                 .Where(x => x.Email.Equals(usermail) && x.Password == password).FirstOrDefault();
            if (auth != null)
            {

                Random random = new Random();
                int voce = random.Next(11111, 99999);
                Verification verification = new Verification();
                verification.Email = usermail;
                verification.ExpireDate = DateTime.UtcNow.AddMinutes(4);
                verification.Code = voce.ToString();
                _context.Add(verification);
                _context.SaveChanges();
                AuthenticationHelper.SendOtpViaEmail(usermail, voce.ToString()); 
                HttpContext.Session.SetInt32("Id", (int)auth.UserId);
                HttpContext.Session.SetString("Email", usermail);
                HttpContext.Session.SetString("Dir", "Login");
                HttpContext.Session.SetString("Role", auth.RoleId+"");
                return RedirectToAction("ConfirmOTP");
            }

            return View("Login");
        }
        public IActionResult ResetPassword()
        {
            return View();
        }
        [HttpPost]
        public IActionResult ResetPassword(string email, string newPassword, string confirmPassword, string phone)
        {
            var auth = _context.Login
                 .Where(x => x.Email == email ).FirstOrDefault();
            if (auth != null)
            {
                var user = _context.User.Where(p => p.Phone == phone && p.UserId== auth.UserId).SingleOrDefault();
                if (user != null)
                {
                    Random random = new Random();
                    int voce = random.Next(11111, 99999);
                    Verification verification = new Verification();
                    verification.Email = email;
                    verification.ExpireDate = DateTime.UtcNow.AddMinutes(4);
                    verification.Code = voce.ToString();
                    _context.Add(verification);
                    _context.SaveChanges();
                    AuthenticationHelper.SendOtpViaEmail(email, voce.ToString());
                    HttpContext.Session.SetInt32("authId", auth.LoginId);
                    HttpContext.Session.SetString("Email", email);
                    HttpContext.Session.SetString("Dir", "Reset");
                    HttpContext.Session.SetString("Password", newPassword);
                    return RedirectToAction("ConfirmOTP");
                    
                }
                else
                {
                    return RedirectToAction("ResetPassword");
                }
             
            }
            return View();
        }
        public IActionResult Registration()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Registration(string Name,IFormFile Image,string code, string PhoneNumber, int Age,string Email, string Password)
        {
            if (ModelState.IsValid)
            {
                if (Image != null)
                {
                    string wRootPath = _env.WebRootPath;
                    string fileName = Guid.NewGuid().ToString() + "_" + Image.FileName;
                    var path = Path.Combine(wRootPath + "/Uploads", fileName);
                    using (var filestream = new FileStream(path, FileMode.Create))
                    {
                        await Image.CopyToAsync(filestream);
                    }
                    User u =new User();
                    u.Image = AuthenticationHelper.CombineEncrypt(fileName);
                    u.Phone = AuthenticationHelper.CombineEncrypt(code + PhoneNumber);    
                    u.Age = Age;
                    u.Name = AuthenticationHelper.CombineEncrypt(Name);  
                    _context.Add(u);
                    await _context.SaveChangesAsync();
                    Login userCredintails = new Login();
                    userCredintails.Email =Email;

                    string hash = AuthenticationHelper.Sha384(Password);
                    userCredintails.Password = hash;
                    userCredintails.RoleId = 1;
                    userCredintails.UserId = _context.User.OrderByDescending(x => x.UserId)
                        .FirstOrDefault().UserId;
                    _context.Login.Add(userCredintails);
                    await _context.SaveChangesAsync();
                    Random random = new Random();
                    int voce = random.Next(11111, 99999);
                    Verification verification = new Verification();
                    verification.Email = Email;
                    verification.ExpireDate = DateTime.UtcNow.AddMinutes(4);
                    verification.Code = voce.ToString();
                    _context.Add(verification);
                    _context.SaveChanges();
                    AuthenticationHelper.SendOtpViaEmail(Email,voce.ToString());
                    HttpContext.Session.SetString("Email",Email);
                    HttpContext.Session.SetString("Dir", "Register");
                    return RedirectToAction("ConfirmOTP");
                    //return RedirectToAction("Login", "Home");
                }

            }
            return RedirectToAction("Index", "Home");
        }
        public IActionResult ConfirmOTP()
        {
            return View();
        }
        [HttpPost]
        public IActionResult ConfirmOTP(string otp)
        {
          string dir = HttpContext.Session.GetString("Dir");
          var verific = _context.Verification.Where(x => x.Code == otp && x.Email==HttpContext.Session.GetString("Email")
          && x.ExpireDate > DateTime.UtcNow).FirstOrDefault();
          if (verific != null)
          {
                if(dir == "Login")
                {
                    if(HttpContext.Session.GetString("Role") == "1")
                    {
                        var cart = _context.Cart.Where(x => x.UserId == HttpContext.Session.GetInt32("Id") && x.IsActive == true).FirstOrDefault();
                        if(cart != null)
                        {
                            HttpContext.Session.SetInt32("CartId",cart.CartId);
                        }
                        else
                        {
                            Cart cart1 = new Cart();
                            cart1.UserId = HttpContext.Session.GetInt32("Id");
                            cart1.IsActive= true;   
                            _context.Cart.Add(cart1);
                            _context.SaveChanges();
                            HttpContext.Session.SetInt32("CartId", cart1.CartId);
                        }
                        return RedirectToAction("Index", "User");
                    }
                    else if(dir == "Reset")
                    {
                        var auth = _context.Login.Where(x => x.LoginId == (int)HttpContext.Session.GetInt32("authId")).SingleOrDefault();
                        if(auth!= null)
                        {
                            string hash = AuthenticationHelper.Sha384(HttpContext.Session.GetString("Password"));
                            auth.Password = hash;
                            _context.Update(auth);
                            _context.SaveChanges();
                        }
                        return RedirectToAction("Login", "Home");
                    }
                    else
                    {
                        return RedirectToAction("Index", "Admin");
                    }
                    
                }
                else
                {
                    return RedirectToAction("Login");

                }
          }

            return RedirectToAction("Login");
        }
        public IActionResult Products()
        {

            var couponDats = _context.Products.ToList();
            var couponCategory = _context.Category.ToList();

            ViewBag.Funds = couponCategory;
            if (couponDats != null)
            {
                var innerJoin = from type in couponCategory
                                join coupon in couponDats
                                on type.CategoryId equals coupon.CategoryId
                                select new ProCategory
                                {
                                    category = type,
                                    product = coupon,
                                };
                return View(innerJoin);
            }
            return RedirectToAction("Index");
        }
        public IActionResult SearchByName(string searchText = null)
        {
            List<Products> getCoupons;
            if (searchText != null && searchText != null)
            {
                getCoupons = _context.Products.Where(item => item.Title.Contains(searchText)).ToList();
                var couponCategory = _context.Category.ToList();
                ViewBag.Funds = couponCategory;
                var innerJoin = from type in couponCategory
                                join tick in getCoupons
                                on type.CategoryId equals tick.CategoryId

                                select new ProCategory
                                {
                                    category = type,
                                    product = tick,
                                };
                return View("Products", innerJoin);
            }
            else
            {
                return RedirectToAction("Products", "User");
            }
        }
        
        public IActionResult FillterCategory(int id)
        {

            List<Products> getProducts;
            getProducts = _context.Products.Where(item => item.CategoryId == id).ToList();
            var Category = _context.Category.ToList();
            ViewBag.Funds = Category;
            var innerJoin = from type in Category
                            join product in getProducts
                            on type.CategoryId equals product.CategoryId

                            select new ProCategory
                            {
                                category = type,
                                product = product,
                            };
            return View("Products", innerJoin);





        }

        [HttpPost]
        public IActionResult Fillter(string name,int? categoryId = null, double? price = null)
        {
            var products = _context.Products.ToList();
            var categories = _context.Category.ToList();
            if(name != null)
            {
                products = _context.Products.Where(x=>x.Title.Contains(name)).ToList();
            }
            if(categoryId != null)
            {
                categories = _context.Category.Where(x => x.CategoryId == categoryId).ToList();
            }
            if (price != null)
            {
                products = _context.Products.Where(x => x.Price >= price).ToList();
            }
            ViewBag.Funds = _context.Category.ToList();
            var innerJoin = from type in categories
                            join product in products
                            on type.CategoryId equals product.CategoryId
                            select new ProCategory
                            {
                                category = type,
                                product = product,
                            };
            return View("Products", innerJoin);
          
        }

        
    }
}
