using System;
using System.Text;
using System.Web.UI;

public class BasePage : Page
{
    protected string FormatMessage(string input)
    {
        var items = input.Split(new[] { '~' }, StringSplitOptions.RemoveEmptyEntries);
        var sb = new StringBuilder();
        sb.Append("Thank you for your request.<ul style='list-style-type:none;padding:0;'>");
        foreach (var item in items)
        {
            sb.Append("<li><span class='form-label small'>" + item.Trim() + "</span></li>");
        }
        sb.Append("</ul>");
        return sb.ToString();
    }

    protected string EscapeJs(string input)
    {
        return input.Replace("'", "\\'").Replace(Environment.NewLine, " ").Replace("\n", " ").Replace("\r", " ");
    }

    public void ShowMessage(string strSuccess, string strInfo, string strWarning, string strDanger)
    {
        string type = "", title = "", mainMessage = "", subtext = "", buttonText = "";

        if (!string.IsNullOrEmpty(strSuccess))
        {
            type = "success"; title = "SUCCESS";
            mainMessage = FormatMessage(strSuccess);
            subtext = "";//Shortly you will find a confirmation in your email.
            buttonText = "Continue";
        }
        else if (!string.IsNullOrEmpty(strInfo))
        {
            type = "info"; title = "INFORMATION";
            mainMessage = FormatMessage(strInfo);
            subtext = "";//Please review the information provided.
            buttonText = "Got it";
        }
        else if (!string.IsNullOrEmpty(strWarning))
        {
            type = "warning"; title = "WARNING";
            mainMessage = FormatMessage(strWarning);
            subtext = "";//You may need to check your input.
            buttonText = "Check Again";
        }
        else if (!string.IsNullOrEmpty(strDanger))
        {
            type = "error"; title = "ERROR!";
            mainMessage = FormatMessage(strDanger);
            subtext = "";//Please try again to complete the request.
            buttonText = "Try Again";
        }
        else return;

        string js = string.Format(@"showCustomAlert('{0}', '{1}', '{2}', '{3}', '{4}');", type, EscapeJs(title), EscapeJs(mainMessage), EscapeJs(subtext), EscapeJs(buttonText));

        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "showAlert", js, true);
    }
    //public void ShowMessage_DOM(string strSuccess, string strInfo, string strWarning, string strDanger, bool redirectToLogin=false)
    //{
    //    string type = "", title = "", mainMessage = "", subtext = "", buttonText = "";

    //    if (!string.IsNullOrEmpty(strSuccess))
    //    {
    //        type = "success"; title = "SUCCESS";
    //        mainMessage = FormatMessage(strSuccess);
    //        subtext = "Shortly you will find a confirmation in your email.";
    //        buttonText = "Continue";
    //    }
    //    else if (!string.IsNullOrEmpty(strInfo))
    //    {
    //        type = "info"; title = "INFORMATION";
    //        mainMessage = FormatMessage(strInfo);
    //        subtext = "Please review the information provided.";
    //        buttonText = "Got it";
    //    }
    //    else if (!string.IsNullOrEmpty(strWarning))
    //    {
    //        type = "warning"; title = "WARNING";
    //        mainMessage = FormatMessage(strWarning);
    //        subtext = "You may need to check your input.";
    //        buttonText = "Check Again";
    //    }
    //    else if (!string.IsNullOrEmpty(strDanger))
    //    {
    //        type = "error"; title = "ERROR!";
    //        mainMessage = FormatMessage(strDanger);
    //        subtext = "Please try again to complete the request.";
    //        buttonText = "Try Again";
    //    }
    //    else return;

    //    // Build the JS to show alert and optionally redirect
    //    string js = $@"
    //window.addEventListener('DOMContentLoaded', function () {{
    //    showCustomAlert('{EscapeJs(type)}', '{EscapeJs(title)}', '{EscapeJs(mainMessage)}', '{EscapeJs(subtext)}', '{EscapeJs(buttonText)}', function () {{
    //        {(redirectToLogin ? "window.location.href = '../hConnect/Login.aspx';" : "")}
    //    }});
    //}});";

    //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "showAlert", js, true);
    //}
    public void ShowMessage_DOM(string strSuccess, string strInfo, string strWarning, string strDanger, string redirectTo = null)
    {
        string type = "", title = "", mainMessage = "", subtext = "", buttonText = "";
        bool bRedirectTo = false;
        if(redirectTo != null || redirectTo != "")
        {
            bRedirectTo = true;
                }

        if (!string.IsNullOrEmpty(strSuccess))
        {
            type = "success"; title = "SUCCESS";
            mainMessage = strSuccess;// FormatMessage(strSuccess);
            subtext = "";//Shortly you will find a confirmation in your email.
            buttonText = "Continue";
        }
        else if (!string.IsNullOrEmpty(strInfo))
        {
            type = "info"; title = "INFORMATION";
            mainMessage = strInfo;//FormatMessage(strInfo);
            subtext = "";//Please review the information provided.
            buttonText = "Got it";
        }
        else if (!string.IsNullOrEmpty(strWarning))
        {
            type = "warning"; title = "WARNING";
            mainMessage = strWarning;// FormatMessage(strWarning);
            subtext = "";//You may need to check your input.
            buttonText = "Check Again";
        }
        else if (!string.IsNullOrEmpty(strDanger))
        {
            type = "error"; title = "ERROR!";
            mainMessage = strDanger;// FormatMessage(strDanger);
            subtext = "";//Please try again to complete the request.
            buttonText = "Try Again";
        }
        else return;

        // Build JS with optional callback
        string js = $@"
    window.addEventListener('DOMContentLoaded', function () {{
        showCustomAlert_COM('{EscapeJs(type)}', '{EscapeJs(title)}', '{EscapeJs(mainMessage)}', '{EscapeJs(subtext)}', '{EscapeJs(buttonText)}', function () {{
            {(bRedirectTo ? redirectTo : "")}
        }});
    }});";

        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "showAlert", js, true);
    }


}
