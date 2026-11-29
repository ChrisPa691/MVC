using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace MvcMovie.Controllers;

public class StoreController : Controller
{
    // GET: /Store/
    public string Index()
    {
        return "Hello from Store.Index()";
    }

    // GET: /Store/Browse?boatid=5
    public string Browse(string boatid)
    {
        string message = WebUtility.HtmlEncode("Store.Browse, boatid = " + boatid);
        return message;
    }

    // GET: /Store/Details/5
    public string Details(int id)
    {
        string message = "Store.Details, ID = " + id;
        return message;
    }
}
