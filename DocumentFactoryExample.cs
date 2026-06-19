using System;

namespace DocumentFactoryExample
{
    // Абстрактний клас Document
    public abstract class Document
    {
        // Абстрактний метод print()
        public abstract void print();

        // Метод prepare_for_printing(), який викликає абстрактний метод print()
        public void prepare_for_printing()
        {
            Console.WriteLine("Підготовка документа до друку...");
            print();
        }
    }

    // Клас PDFDocument наслідує Document
    public class PDFDocument : Document
    {
        public override void print()
        {
            Console.WriteLine("Друк PDF-документа.");
        }
    }

    // Клас WordDocument наслідує Document
    public class WordDocument : Document
    {
        public override void print()
        {
            Console.WriteLine("Друк Word-документа.");
        }
    }

    // Клас ExcelDocument наслідує Document
    public class ExcelDocument : Document
    {
        public override void print()
        {
            Console.WriteLine("Друк Excel-документа.");
        }
    }

    // Клас DocumentFactory з фабричним методом
    public class DocumentFactory
    {
        public static Document CreateDocument(string documentType)
        {
            switch (documentType.ToLower())
            {
                case "pdf":
                    return new PDFDocument();

                case "word":
                    return new WordDocument();

                case "excel":
                    return new ExcelDocument();

                default:
                    throw new ArgumentException("Невідомий тип документа.");
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Document pdf = DocumentFactory.CreateDocument("pdf");
            pdf.prepare_for_printing();

            Document word = DocumentFactory.CreateDocument("word");
            word.prepare_for_printing();

            Document excel = DocumentFactory.CreateDocument("excel");
            excel.prepare_for_printing();

            Console.ReadKey();
        }
    }
}
