using System.Net;
using System.Text;
using ApiGateway.UseCases.GetAssignmentSubmissions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace ApiGateway.Presentation.Endpoints;

public static class BuildReportPageEndpoints
{
    public static WebApplication MapBuildReportPageEndpoints(this WebApplication app)
    {
        app.MapGet("/reports/{assignmentId:guid}", async (Guid assignmentId,
            IGetAssignmentSubmissionsRequestHandler handler, CancellationToken cancellationToken) =>
        {
            var request = new GetAssignmentSubmissionsRequest(assignmentId);
            var response = await handler.HandleAsync(request, cancellationToken);

            var html = new StringBuilder();

            html.Append("""
                <!DOCTYPE html>
                <html lang="ru">
                <head>
                    <meta charset="UTF-8">
                    <title>ВышBuild — Build Reports</title>
                    <style>
                        body {
                            font-family: Arial, sans-serif;
                            max-width: 1000px;
                            margin: 40px auto;
                            padding: 0 20px;
                            background: #f5f5f5;
                            color: #222;
                        }
                        .report {
                            background: white;
                            padding: 20px;
                            margin-bottom: 20px;
                            border-radius: 8px;
                        }
                        .success { color: green; }
                        .failed { color: red; }
                        .check {
                            border-top: 1px solid #ddd;
                            padding: 10px 0;
                        }
                        .message { color: #666; }
                    </style>
                </head>
                <body>
                    <h1>ВышBuild — Build Reports</h1>
                """);

            html.Append($"<p>Assignment ID: {assignmentId}</p>");

            foreach (var submission in response.Submissions)
            {
                html.Append("<div class='report'>");

                html.Append($"<h2>Submission: {submission.SubmissionId}</h2>");
                html.Append($"<p>Student ID: {submission.StudentId}</p>");
                html.Append($"<p>Submitted at: {submission.SubmittedAt:dd.MM.yyyy HH:mm}</p>");

                if (submission.BuildReport is null)
                {
                    html.Append("<p class='failed'>Build report is unavailable.</p>");
                }
                else
                {
                    var report = submission.BuildReport;
                    var isSuccessful = report.Status == 0;

                    html.Append($"<h3>Report: {report.ReportId}</h3>");
                    html.Append($"<p class='{(isSuccessful ? "success" : "failed")}'>" +
                        $"Status: {(isSuccessful ? "Success" : "Failed")}</p>");

                    foreach (var check in report.Checks)
                    {
                        var checkClass = check.IsSuccessful ? "success" : "failed";
                        var checkStatus = check.IsSuccessful ? "Passed" : "Failed";

                        html.Append("<div class='check'>");
                        html.Append($"<strong>{WebUtility.HtmlEncode(check.CheckName)}</strong>");
                        html.Append($"<span class='{checkClass}'> — {checkStatus}</span>");
                        html.Append($"<p class='message'>{WebUtility.HtmlEncode(check.Message)}</p>");
                        html.Append("</div>");
                    }
                }

                html.Append("</div>");
            }

            html.Append("</body></html>");

            return Results.Content(html.ToString(), "text/html; charset=utf-8");
        });

        return app;
    }
}
