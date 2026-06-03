using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace AmazonApi.Models
{
    public class Category
    {
        public int Id {get;set;}
        public string?  Name {get;set;}
        public string? Description {get;set;}
        public List<Product> Products {get;set;}
    }
    public class Product
    {
        public int Id {get;set;}
        public string? Name {get;set;}
        public decimal Price{get;set;}
        public int CategoryId {get;set;}
        public Category Category {get;set;}
        public List<OrderItem> OrderItems {get;set;}
        public List<Review> Reviews{get;set;}
    }
    public class User
    {
        public int Id {get;set;}
        public string? Name {get;set;}
        public string? Email {get;set;}
        public string? PasswordHash { get; set; }  // Add this
        public string? Role { get; set; }
        public List<Order> Orders {get;set;}
        public List<Review> Reviews {get;set;}
    }
    public class Order
    {
        public int Id {get;set;}
        public DateTime OrderTime {get;set;}
        public decimal Total {get;set;}
        public int UserId {get;set;}
        public User User  {get;set;}
        public List<OrderItem> OrderItems {get;set;}
    }
    public class OrderItem
    {
        public int Id {get;set;}
        public int Quantity {get;set;}
        public decimal UnitPrice {get;set;}
        public int OrderId {get;set;}
        public int ProductId {get;set;}
        public Order Order{get;set;}
        public Product Product {get;set;}
    }
    public class Review
    {
        public int Id {get;set;}
        public int Rating {get;set;}
        public string? Comment {get;set;}
        public DateTime ReviewTime {get;set;}
        public int ProductId {get;set;}
        public int UserId{get;set;}
        public User User{get;set;}
        public Product Product {get;set;}
    }
}