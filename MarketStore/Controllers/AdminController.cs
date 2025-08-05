using SecureCart.Helper;
using SecureCart.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace SecureCart.Controllers
{
    public class AdminController : Controller
    {
        private readonly ShieldPayContext _context;
        private readonly IWebHostEnvironment _env;
        public AdminController(ShieldPayContext contea, IWebHostEnvironment webHostEnvironment)
        {
            _context = contea;
            _env = webHostEnvironment;
        }

        public IActionResult Index()
        {

            int? areThereId = HttpContext.Session.GetInt32("Id");
            if (areThereId != null && HttpContext.Session.GetString("Role") == "2")
            {
                var user = _context.User.Where(x => x.UserId == HttpContext.Session.GetInt32("Id")).ToList();
                var login = _context.Login.Where(x => x.UserId == HttpContext.Session.GetInt32("Id")).ToList();

                var profile = from u in user
                              join l in login
                            on u.UserId equals l.UserId
                              select new PersonProfile
                              {
                                  User = u,
                                  Login = l,
                                  Email =l.Email,
                                  Image = AuthenticationHelper.CombineDecrypt(u.Image),
                                  Name = AuthenticationHelper.CombineDecrypt(u.Name),
                                  Phone = AuthenticationHelper.CombineDecrypt(u.Phone),
                              };
                return View(profile.ElementAt(0));
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateProfile(string email, string name, string phone, string password, IFormFile image)
        {
            int? areThereId = HttpContext.Session.GetInt32("Id");
            if (areThereId != null && HttpContext.Session.GetString("Role") == "2")
            {
                var user = _context.User.Where(x => x.UserId == HttpContext.Session.GetInt32("Id")).Single();
                var login = _context.Login.Where(x => x.UserId == HttpContext.Session.GetInt32("Id")).Single();

                if (image != null)
                {
                    String wRootPath = _env.WebRootPath;

                    String fileName = Guid.NewGuid().ToString() + "_" + image.FileName;
                    var path1 = Path.Combine(wRootPath + "/Uploads", fileName);

                    using (var filestream = new FileStream(path1, FileMode.Create))
                    {
                        await image.CopyToAsync(filestream);
                    }
                    user.Image = AuthenticationHelper.CombineEncrypt(fileName);

                }
                //Market Store
                user.Name = AuthenticationHelper.CombineEncrypt(name);
                user.Phone = AuthenticationHelper.CombineEncrypt(phone);
                login.Email = email;
                login.Password = password;
                _context.Update(login);
                _context.Update(user);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }
        }
        public IActionResult MainData()
        {
            int? areThereId = HttpContext.Session.GetInt32("Id");
            if (areThereId != null && HttpContext.Session.GetString("Role") == "2")
            {
                ViewBag.ProductTotal = _context.Products.Count();
                ViewBag.messageTotal = _context.Testimonials.Count();
                ViewBag.cutomerTotal = _context.User.Count();
                ViewBag.renvue = _context.Sailing.Sum(record => record.Revenue);
                return View();
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }
        }

        public IActionResult UserMessages()
        {
            int? areThereId = HttpContext.Session.GetInt32("Id");
            if (areThereId != null && HttpContext.Session.GetString("Role") == "2")
            {
                var usersFeed = _context.Testimonials.Where(x => x.IsAccepted != true).ToList();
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
            else
            {
                return RedirectToAction("Login", "Home");
            }
        }
        public IActionResult RejectTesitominals(int id)
        {
            int? areThereId = HttpContext.Session.GetInt32("Id");
            if (areThereId != null && HttpContext.Session.GetString("Role") == "2")
            {

                var test = _context.Testimonials.Where(x => x.TestimonialsId == id).SingleOrDefault();
                if (test == null)
                {
                    return NotFound();
                }
                //test.IsAccepted = false;
                _context.Remove(test);
                _context.SaveChanges();
                return RedirectToAction("UserMessages");
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }

        }

        public IActionResult AcceptTesitominals(int id)
        {
            int? areThereId = HttpContext.Session.GetInt32("Id");
            if (areThereId != null && HttpContext.Session.GetString("Role") == "2")
            {
                var test = _context.Testimonials.Where(x => x.TestimonialsId == id).SingleOrDefault();
                if (test == null)
                {
                    return NotFound();
                }
                test.IsAccepted = true;
                _context.Update(test);
                _context.SaveChanges();

                return RedirectToAction("UserMessages");
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }

        }
        public IActionResult InsertCategory()
        {
            int? areThereId = HttpContext.Session.GetInt32("Id");
            if (areThereId != null && HttpContext.Session.GetString("Role") == "2")
            {
                return View();
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }
        }

        [HttpPost]
        public IActionResult InsertCategory(string name)
        {
            int? areThereId = HttpContext.Session.GetInt32("Id");
            if (areThereId != null && HttpContext.Session.GetString("Role") == "2")
            {
                Category category = new Category();
                category.Name = name;

                _context.Add(category);
                _context.SaveChanges();

                return RedirectToAction("Depatments");
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }

        }
        public IActionResult DeleteCategory(int id)
        {
            int? areThereId = HttpContext.Session.GetInt32("Id");
            if (areThereId != null && HttpContext.Session.GetString("Role") == "2")
            {
                var category = _context.Category.Where(x => x.CategoryId == id).SingleOrDefault();
                if (category != null)
                {
                    _context.Remove(category);
                }


                _context.SaveChanges();

                return RedirectToAction("Depatments");
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }

        }

        public IActionResult Depatments()
        {
            int? areThereId = HttpContext.Session.GetInt32("Id");
            if (areThereId != null && HttpContext.Session.GetString("Role") == "2")
            {
                return View(_context.Category.ToList());
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }
        }

        public IActionResult Logout()
        {

            HttpContext.Session.Clear();

            return RedirectToAction("Index", "Home");
        }
        //********************************************************

        public IActionResult Products()
        {
            int? areThereId = HttpContext.Session.GetInt32("Id");
            if (areThereId != null && HttpContext.Session.GetString("Role") == "2")
            {
                return View(_context.Products.ToList());
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }
        }
        public IActionResult AddProducts()
        {
            int? areThereId = HttpContext.Session.GetInt32("Id");
            if (areThereId != null && HttpContext.Session.GetString("Role") == "2")
            {
                return View(_context.Category.ToList());
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }
        }
        [HttpPost]
        public async Task<IActionResult> AddProducts(string title, int quan, double price
            , string dsc, string provider, int categoryId, IFormFile Image)
        {
            int? areThereId = HttpContext.Session.GetInt32("Id");
            if (areThereId != null && HttpContext.Session.GetString("Role") == "2")
            {
                Products products = new Products();
                if (Image != null)
                {
                    string wRootPath = _env.WebRootPath;
                    string fileName = Guid.NewGuid().ToString() + "_" + Image.FileName;
                    var path = Path.Combine(wRootPath + "/Uploads", fileName);
                    using (var filestream = new FileStream(path, FileMode.Create))
                    {
                        products.Image = fileName;
                        await Image.CopyToAsync(filestream);
                    }
                }

                products.Title = title;
                products.Price = price;
                products.Quantity = quan;
                products.AddingDate = DateTime.Now;
                products.Description = dsc;
                products.ProvidedCompany = provider;
                products.CategoryId = categoryId;
                _context.Add(products);
                await _context.SaveChangesAsync();
                return RedirectToAction("Products");
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }

        }

        public IActionResult EditProduct(int id)
        {
            int? areThereId = HttpContext.Session.GetInt32("Id");
            if (areThereId != null && HttpContext.Session.GetString("Role") == "2")
            {

                return View(Tuple.Create(_context.Category.ToList(), _context.Products.Where(x => x.ProductsId == id).FirstOrDefault()));
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }
        }
        [HttpPost]
        public async Task<IActionResult> EditProduct(int id, string title, int quan, double price
            , string dsc, string provider, int categoryId, IFormFile Image)
        {
            int? areThereId = HttpContext.Session.GetInt32("Id");
            if (areThereId != null && HttpContext.Session.GetString("Role") == "2")
            {
                var products = _context.Products.Where(x => x.ProductsId == id).FirstOrDefault();
                if (Image != null)
                {
                    string wRootPath = _env.WebRootPath;
                    string fileName = Guid.NewGuid().ToString() + "_" + Image.FileName;
                    var path = Path.Combine(wRootPath + "/Uploads", fileName);
                    using (var filestream = new FileStream(path, FileMode.Create))
                    {
                        products.Image = fileName;
                        await Image.CopyToAsync(filestream);
                    }
                }
                products.Title = title;
                products.Price = price;
                products.Quantity = quan;
                products.AddingDate = DateTime.Now;
                products.Description = dsc;
                products.ProvidedCompany = provider;
                products.CategoryId = categoryId;
                _context.Update(products);
                await _context.SaveChangesAsync();
                return RedirectToAction("Products");
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }

        }

        public IActionResult DeleteProduct(int id)
        {
            int? areThereId = HttpContext.Session.GetInt32("Id");
            if (areThereId != null && HttpContext.Session.GetString("Role") == "2")
            {
                var pro = _context.Products.Where(x => x.ProductsId == id).SingleOrDefault();
                if (pro != null)
                {
                    _context.Remove(pro);
                    _context.SaveChanges();
                }

                return RedirectToAction("Products");
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }
        }
        //********************************************************
        public IActionResult Sailing()
        {
            int? areThereId = HttpContext.Session.GetInt32("Id");
            if (areThereId != null && HttpContext.Session.GetString("Role") == "2")
            {
                var customer = _context.User.ToList();
                var carts = _context.Cart.Where(cart => cart.IsActive == false).ToList();
                var sailing = _context.Sailing.ToList();

                var myRecentOrder = from c in customer
                                    join
                                  cat in carts on c.UserId equals cat.UserId
                                    join s in sailing on cat.CartId equals s.CartId
                                    select new OrderDetails
                                    {
                                        User = c,
                                        Cart = cat,
                                        Order = s
                                    };



                return View(myRecentOrder);
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }
        }
        [HttpPost]
        public IActionResult FillterSailing(DateTime? start, DateTime? end)
        {
            int? areThereId = HttpContext.Session.GetInt32("Id");
            if (areThereId != null && HttpContext.Session.GetString("Role") == "2")
            {
                if (start != null && end != null)
                {
                    var customer = _context.User.ToList();
                    var carts = _context.Cart.Where(cart => cart.IsActive == false).ToList();
                    var sailing = _context.Sailing.Where(x => x.SaleDate >= start && x.SaleDate <= end).ToList();

                    var myRecentOrder = from c in customer
                                        join cat
                                        in carts on c.UserId equals cat.UserId
                                        join s in sailing on cat.CartId equals s.CartId
                                        select new OrderDetails
                                        {
                                            User = c,
                                            Cart = cat,
                                            Order = s
                                        };




                    return View("Sailing", myRecentOrder);
                }
                else if (start != null && end == null)
                {
                    var customer = _context.User.ToList();
                    var carts = _context.Cart.Where(cart => cart.IsActive == false).ToList();
                    var sailing = _context.Sailing.Where(x => x.SaleDate >= start).ToList();

                    var myRecentOrder = from c in customer
                                        join
                                      cat in carts on c.UserId equals cat.UserId
                                        join s in sailing on cat.CartId equals s.CartId
                                        select new OrderDetails
                                        {
                                            User = c,
                                            Cart = cat,
                                            Order = s
                                        };




                    return View("Sailing", myRecentOrder);
                }
                else if (start == null && end != null)
                {
                    var customer = _context.User.ToList();
                    var carts = _context.Cart.Where(cart => cart.IsActive == false).ToList();
                    var sailing = _context.Sailing.Where(x => x.SaleDate <= end).ToList();

                    var myRecentOrder = from c in customer
                                        join
                                      cat in carts on c.UserId equals cat.UserId
                                        join s in sailing on cat.CartId equals s.CartId
                                        select new OrderDetails
                                        {
                                            User = c,
                                            Cart = cat,
                                            Order = s
                                        };



                    return View("Sailing", myRecentOrder);
                }
                else
                {
                    return RedirectToAction("Sailing", "Admin");
                }
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }

        }
        public IActionResult Renuve()
        {
            int? areThereId = HttpContext.Session.GetInt32("Id");
            if (areThereId != null && HttpContext.Session.GetString("Role") == "2")
            {
                var customer = _context.User.ToList();
                var carts = _context.Cart.Where(cart => cart.IsActive == false).ToList();
                var sailing = _context.Sailing.ToList();

                var myRecentOrder = from c in customer
                                    join
                                  cat in carts on c.UserId equals cat.UserId
                                    join s in sailing on cat.CartId equals s.CartId
                                    select new OrderDetails
                                    {
                                        User = c,
                                        Cart = cat,
                                        Order = s
                                    };



                return View(myRecentOrder);
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }


        }
        [HttpPost]
        public IActionResult FillterRenuve(DateTime? start, DateTime? end)
        {
            int? areThereId = HttpContext.Session.GetInt32("Id");
            if (areThereId != null && HttpContext.Session.GetString("Role") == "2")
            {
                if (start != null && end != null)
                {
                    var customer = _context.User.Where(user => user.UserId == HttpContext.Session.GetInt32("Id")).ToList();
                    var carts = _context.Cart.Where(cart => cart.UserId == HttpContext.Session.GetInt32("Id") && cart.IsActive == false).ToList();
                    var sailing = _context.Sailing.Where(x => x.SaleDate >= start && x.SaleDate <= end).ToList();

                    var myRecentOrder = from c in customer
                                        join
                                      cat in carts on c.UserId equals cat.UserId
                                        join s in sailing on cat.CartId equals s.CartId
                                        select new OrderDetails
                                        {
                                            User = c,
                                            Cart = cat,
                                            Order = s
                                        };




                    return View("Renuve", myRecentOrder);
                }
                else if (start != null && end == null)
                {
                    var customer = _context.User.Where(user => user.UserId == HttpContext.Session.GetInt32("Id")).ToList();
                    var carts = _context.Cart.Where(cart => cart.UserId == HttpContext.Session.GetInt32("Id") && cart.IsActive == false).ToList();
                    var sailing = _context.Sailing.Where(x => x.SaleDate >= start).ToList();

                    var myRecentOrder = from c in customer
                                        join
                                      cat in carts on c.UserId equals cat.UserId
                                        join s in sailing on cat.CartId equals s.CartId
                                        select new OrderDetails
                                        {
                                            User = c,
                                            Cart = cat,
                                            Order = s
                                        };



                    return View("Renuve", myRecentOrder);
                }
                else if (start == null && end != null)
                {
                    var customer = _context.User.Where(user => user.UserId == HttpContext.Session.GetInt32("Id")).ToList();
                    var carts = _context.Cart.Where(cart => cart.UserId == HttpContext.Session.GetInt32("Id") && cart.IsActive == false).ToList();
                    var sailing = _context.Sailing.Where(x => x.SaleDate <= end).ToList();

                    var myRecentOrder = from c in customer
                                        join
                                      cat in carts on c.UserId equals cat.UserId
                                        join s in sailing on cat.CartId equals s.CartId
                                        select new OrderDetails
                                        {
                                            User = c,
                                            Cart = cat,
                                            Order = s
                                        };



                    return View("Renuve", myRecentOrder);
                }
                else
                {
                    return RedirectToAction("Renuve", "Admin");
                }
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }


        }

    }
}
