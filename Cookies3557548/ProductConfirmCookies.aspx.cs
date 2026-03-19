using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Cookies3557548
{
    public partial class ProductConfirmCookies : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            lblCategory.Text = Request.Cookies["ddlCategory"].Value;
            lblSupplier.Text = Request.Cookies["ddlSupplier"].Value;
            lblProduct.Text = Request.Cookies["strProduct"].Value;
            lblDescription.Text=Request.Cookies["strDescription"].Value;
            lblImage.Text=Request.Cookies["strImage"].Value;
            Decimal decPrice = Convert.ToDecimal(Request.Cookies["decPrice"].Value);
            lblPrice.Text= decPrice.ToString("c");
            lblNumberInStock.Text = Request.Cookies["byNumberInStock"].Value;
            lblValueInStock.Text = Request.Cookies["byReorderLevel"].Value;
            lblValueOnOrder.Text = Request.Cookies["byReorderLevel"].Value;
            //Compute and Display the values
            Byte bytNumberInStock = Convert.ToByte(Request.Cookies["byNumberInStock"].Value);
            Byte bytReorderLevel = Convert.ToByte(Request.Cookies["byReorderLevel"].Value);
            Decimal decValueInStock = decPrice * bytNumberInStock;
            Decimal decValueOnOrder = decPrice * bytReorderLevel;
            lblValueInStock.Text = decValueInStock.ToString("c", new CultureInfo("en-US"));
            lblValueOnOrder.Text = decValueOnOrder.ToString("c", new CultureInfo("en-US"));
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            Response.Redirect("WebForm1.aspx");
        }
    }
}