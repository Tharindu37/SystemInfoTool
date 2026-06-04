using System;
using System.IO;
using System.Text.Json;
using ClosedXML.Excel;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using SystemInfoTool.Models;

namespace SystemInfoTool.Services;

public class ExportService
{
    private readonly HardwareService hardware =
        new();

    private readonly string reportsFolder =
        Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            "Reports");

    public ExportService()
    {
        Directory.CreateDirectory(reportsFolder);
    }

    public string ExportJson()
    {
        SystemReport report =
            hardware.GetFullReport();

        string json =
            JsonSerializer.Serialize(
                report,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

        string file =
            Path.Combine(
                reportsFolder,
                $"SystemReport_{DateTime.Now:yyyyMMddHHmmss}.json");

        File.WriteAllText(file, json);

        return file;
    }

    public string ExportExcel()
    {
        SystemReport report =
            hardware.GetFullReport();

        string file =
            Path.Combine(
                reportsFolder,
                $"SystemReport_{DateTime.Now:yyyyMMddHHmmss}.xlsx");

        using XLWorkbook workbook = new();

        var ws =
            workbook.Worksheets.Add("System");

        ws.Cell(1, 1).Value = "CPU";
        ws.Cell(1, 2).Value = report.Cpu.Name;

        ws.Cell(2, 1).Value = "CPU Temp";
        ws.Cell(2, 2).Value = report.Cpu.Temperature;

        ws.Cell(3, 1).Value = "RAM";
        ws.Cell(3, 2).Value =
            report.Ram.InstalledGB + " GB";

        ws.Cell(4, 1).Value = "GPU";
        ws.Cell(4, 2).Value = report.Gpu.Name;

        workbook.SaveAs(file);

        return file;
    }

    public string ExportPdf()
    {
        SystemReport report =
            hardware.GetFullReport();

        string file =
            Path.Combine(
                reportsFolder,
                $"SystemReport_{DateTime.Now:yyyyMMddHHmmss}.pdf");

        PdfDocument pdf = new();

        PdfPage page = pdf.AddPage();

        XGraphics gfx =
            XGraphics.FromPdfPage(page);

        XFont titleFont =
            new("Arial", 16);

        XFont textFont =
            new("Arial", 11);

        int y = 40;

        gfx.DrawString(
            "System Information Report",
            titleFont,
            XBrushes.Black,
            40,
            y);

        y += 40;

        gfx.DrawString(
            $"CPU : {report.Cpu.Name}",
            textFont,
            XBrushes.Black,
            40,
            y);

        y += 20;

        gfx.DrawString(
            $"CPU Temp : {report.Cpu.Temperature:F1} °C",
            textFont,
            XBrushes.Black,
            40,
            y);

        y += 20;

        gfx.DrawString(
            $"RAM : {report.Ram.InstalledGB} GB",
            textFont,
            XBrushes.Black,
            40,
            y);

        y += 20;

        gfx.DrawString(
            $"RAM Speed : {report.Ram.SpeedMHz} MT/s",
            textFont,
            XBrushes.Black,
            40,
            y);

        y += 20;

        gfx.DrawString(
            $"GPU : {report.Gpu.Name}",
            textFont,
            XBrushes.Black,
            40,
            y);

        y += 20;

        gfx.DrawString(
            $"GPU Memory : {report.Gpu.MemoryGB:F1} GB",
            textFont,
            XBrushes.Black,
            40,
            y);

        y += 30;

        foreach (var disk in report.Disks)
        {
            gfx.DrawString(
                $"Disk : {disk.Model}",
                textFont,
                XBrushes.Black,
                40,
                y);

            y += 20;

            gfx.DrawString(
                $"Size : {disk.SizeGB:F0} GB",
                textFont,
                XBrushes.Black,
                60,
                y);

            y += 25;
        }

        pdf.Save(file);

        return file;
    }
}

