using BestStore.Models;
using BestStore.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BestStore.Controllers
{
    [Authorize(Roles = "admin")]
    [Route("/Admin/[controller]/{action=Index}/{id?}")]
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext context;
		private readonly IWebHostEnvironment environment;
        private readonly int pageSize = 5;
		public ProductsController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            this.context = context;
			this.environment = environment;
		}
        public IActionResult Index(int pageIndex, string? search, string? column, string? orderBy)
        {
            IQueryable<Product> qurey = context.Products;

            // search functionality
            if(search != null)
            {
                qurey = qurey.Where(p => p.Name.Contains(search) || p.Brand.Contains(search));
            }

            // sort functionality
            string[] validColumn = { "Id", "Name", "Brand", "Category", "Price", "CreatedAt" };
            string[] validOrderBy = { "desc", "asc" };

            if (!validColumn.Contains(column))
            {
                column = "Id";
            }
            if (!validOrderBy.Contains(orderBy))
            {
                orderBy = "desc";
            }

            if (column == "Name")
            {
                if(orderBy == "asc")
                {
					qurey = qurey.OrderBy(p => p.Name);
				}
                else
                {
					qurey = qurey.OrderByDescending(p => p.Name);
				}
            }
            else if (column == "Brand")
			{
				if (orderBy == "asc")
				{
					qurey = qurey.OrderBy(p => p.Brand);
				}
				else
				{
					qurey = qurey.OrderByDescending(p => p.Brand);
				}
			}
            else if (column == "Category")
			{
				if (orderBy == "asc")
				{
					qurey = qurey.OrderBy(p => p.Category);
				}
				else
				{
					qurey = qurey.OrderByDescending(p => p.Category);
				}
			}
            else if (column == "Price")
			{
				if (orderBy == "asc")
				{
					qurey = qurey.OrderBy(p => p.Price);
				}
				else
				{
					qurey = qurey.OrderByDescending(p => p.Price);
				}
			}
            else if (column == "CreateAt")
			{
				if (orderBy == "asc")
				{
					qurey = qurey.OrderBy(p => p.CreatedAt);
				}
				else
				{
					qurey = qurey.OrderByDescending(p => p.CreatedAt);
				}
			}
			else
			{
				if (orderBy == "asc")
				{
					qurey = qurey.OrderBy(p => p.Id);
				}
				else
				{
					qurey = qurey.OrderByDescending(p => p.Id);
				}
			}

			//qurey = qurey.OrderByDescending(p => p.Id);

			//pageination functionality
			if (pageIndex < 1)
            {
                pageIndex = 1;
            }

            decimal count = qurey.Count();
            int totalPages = (int) Math.Ceiling(count/ pageSize);
            qurey = qurey.Skip((pageIndex - 1) * pageSize).Take(pageSize);

            ViewData["PageIndex"] = pageIndex;
            ViewData["TotalPages"] = totalPages;

            ViewData["Search"] = search ?? "";

            ViewData["Column"] = column;
            ViewData["OrderBy"] = orderBy;


            var products = qurey.ToList();

            return View(products);
        }
        public IActionResult Create() 
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(ProductDto productDto)
        {
            if(productDto.ImageFile == null)
            {
                ModelState.AddModelError("ImageFile", "The image file is required");
            }

            if (!ModelState.IsValid)
            {
                return View(productDto);
            }

            //save the image file 

            string newFileName = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            newFileName += Path.GetExtension(productDto.ImageFile!.FileName);

            string imageFullPath = environment.WebRootPath + "/products/" + newFileName;
            using (var stream = System.IO.File.Create(imageFullPath))
            {
                productDto.ImageFile.CopyTo(stream);
            }

            //save the new product in the database

            Product product = new Product()
            {
                Name = productDto.Name,
                Brand = productDto.Brand,
                Category = productDto.Category,
                Price = productDto.Price,
                Description = productDto.Description,
                ImageFileName = newFileName,
                CreatedAt = DateTime.Now
            };

            context.Products.Add(product);
            context.SaveChanges(); 
            return RedirectToAction("Index", "Products");
        }


        public IActionResult Edit(int id)
        {
            var product = context.Products.Find(id);

            if(product == null)
            {
                return RedirectToAction("Index", "Products");
            }

            //Create ProductDto From product
            var productDto = new ProductDto()
            {
                Name = product.Name,
                Brand = product.Brand,
                Category = product.Brand,
                Price = product.Price,
                Description = product.Description
            };

            ViewData["ProductId"] = product.Id;
            ViewData["ImageFileName"] = product.ImageFileName;
            ViewData["CreateAt"] = product.CreatedAt.ToString("MM/dd/yyyy");

            return View(productDto);
        }

        [HttpPost]
        public IActionResult Edit(int id, ProductDto productDto) 
        {
            var product = context.Products.Find(id);

            if (product == null)
            {
                return RedirectToAction("Index", "Products");
            }

            if (!ModelState.IsValid)
            {
                ViewData["ProductId"] = product.Id;
                ViewData["ImageFileName"] = product.ImageFileName;
                ViewData["CreateAt"] = product.CreatedAt.ToString("MM/dd/yyyy");
                return View(productDto);
            }

            //update the image file if we have a new image file 

            string newFileName = product.ImageFileName;
            if(productDto.ImageFile != null)
            {
				newFileName = DateTime.Now.ToString("yyyyMMddHHmmssfff");
				newFileName += Path.GetExtension(productDto.ImageFile!.FileName);

				string imageFullPath = environment.WebRootPath + "/products/" + newFileName;
				using (var stream = System.IO.File.Create(imageFullPath))
				{
					productDto.ImageFile.CopyTo(stream);
				}

                // delete the old image 
                string oldImageFullPath = environment.WebRootPath + "/products/" + product.ImageFileName;
                System.IO.File.Delete(oldImageFullPath);
			}


            product.Name = productDto.Name;
            product.Brand = productDto.Brand;
            product.Category = productDto.Category;
            product.Price = productDto.Price;
            product.Description = productDto.Description;
            product.ImageFileName = newFileName;

            context.SaveChanges();
            return RedirectToAction("Index", "Products");
		}

        public IActionResult Delete(int id)
        {
            var product = context.Products.Find(id);
            if (product == null)
            {
                return RedirectToAction("Index", "Product");

            }

            string imageFullPath = environment.WebRootPath + "/products/" + product.ImageFileName;
            System.IO.File.Delete(imageFullPath);

            context.Products.Remove(product);
            context.SaveChanges(true);

            return RedirectToAction("Index", "Products");
        }

      
    }
}
