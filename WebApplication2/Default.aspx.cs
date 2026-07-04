using System;
using System.Collections.Generic;
using System.Configuration.Provider;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;

namespace WebApplication2
{
    public partial class _Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            < connectionStrings >
  < add name = "MASTER"
       connectionString = "Data Source=.;Initial Catalog=TRINADHVENKATES;Integrated Security=True"
       providerName = "System.Data.SqlClient" />
</ connectionStrings >
        }
    }
}