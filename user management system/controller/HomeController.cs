using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using user_management_system.models;
using user_management_system.models.Repository;

namespace user_management_system.controller
{ 
    public class HomeController : Controller
    {
        repositoy<User> userRepos;
        public HomeController(repositoy<User> repositoy)
        {
            userRepos = repositoy;
        }
        public IActionResult Index()
        {
            var data = userRepos.view();
            return View(data);
        }
        public IActionResult Details(int id) {
            var data = userRepos.Find(id);
            return View();
        }
        public IActionResult Create() 
        {
            return View();
        }
        [HttpPost]

        public IActionResult Create(User collection) 
        {
            userRepos.Add(collection);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var data = userRepos.Find(id);
            return View(data);
        }
        [HttpPost]
        public IActionResult Edit(int id, User Collection)
        {
            userRepos.Update(id, Collection);
            return RedirectToAction(nameof(Index));
            return View();
        }

        public IActionResult delete(int id) 
        {
            var data = userRepos.Find(id);
            return View();
        }
        [HttpPost]
        public IActionResult delete(int id, User collection)

        {
            userRepos.Delete(id, collection);
            return RedirectToAction(nameof(Index));

        }
    }
}
