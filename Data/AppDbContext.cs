using Microsoft.EntityFrameworkCore;
using NhaMinh.API.Entities;

namespace NhaMinh.API.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Topping> Toppings => Set<Topping>();
    public DbSet<Drink> Drinks => Set<Drink>();
    public DbSet<DrinkSize> DrinkSizes => Set<DrinkSize>();
    public DbSet<DiningTable> Tables => Set<DiningTable>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<CartItemTopping> CartItemToppings => Set<CartItemTopping>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<OrderItemTopping> OrderItemToppings => Set<OrderItemTopping>();
    public DbSet<Expense> Expenses => Set<Expense>();
    public DbSet<Banner> Banners => Set<Banner>();
    public DbSet<Voucher> Vouchers => Set<Voucher>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<ChatConversation> ChatConversations => Set<ChatConversation>();
    public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        Configure<User>(modelBuilder, "TBL_USERS");
        Configure<Category>(modelBuilder, "TBL_CATEGORIES");
        Configure<Topping>(modelBuilder, "TBL_TOPPINGS");
        Configure<Drink>(modelBuilder, "TBL_DRINKS");
        Configure<DrinkSize>(modelBuilder, "TBL_DRINK_SIZES");
        Configure<DiningTable>(modelBuilder, "TBL_TABLES");
        Configure<CartItem>(modelBuilder, "TBL_CART_ITEMS");
        Configure<CartItemTopping>(modelBuilder, "TBL_CART_ITEM_TOPPINGS");
        Configure<Order>(modelBuilder, "TBL_ORDERS");
        Configure<OrderItem>(modelBuilder, "TBL_ORDER_ITEMS");
        Configure<OrderItemTopping>(modelBuilder, "TBL_ORDER_ITEM_TOPPINGS");
        Configure<Expense>(modelBuilder, "EXPENSES");
        Configure<Banner>(modelBuilder, "TBL_BANNERS");
        Configure<Voucher>(modelBuilder, "TBL_VOUCHERS");
        Configure<Review>(modelBuilder, "TBL_REVIEWS");
        Configure<ChatConversation>(modelBuilder, "TBL_CHAT_CONVERSATIONS");
        Configure<ChatMessage>(modelBuilder, "TBL_CHAT_MESSAGES");

        modelBuilder.Entity<User>().Property(x => x.Id).HasColumnName("ID");
        modelBuilder.Entity<User>().Property(x => x.FullName).HasColumnName("FULL_NAME");
        modelBuilder.Entity<User>().Property(x => x.Email).HasColumnName("EMAIL");
        modelBuilder.Entity<User>().Property(x => x.PasswordHash).HasColumnName("PASSWORD_HASH");
        modelBuilder.Entity<User>().Property(x => x.PhoneNumber).HasColumnName("PHONE_NUMBER");
        modelBuilder.Entity<User>().Property(x => x.CreatedDate).HasColumnName("CREATED_DATE");
        modelBuilder.Entity<User>().Property(x => x.UpdatedDate).HasColumnName("UPDATED_DATE");
        modelBuilder.Entity<User>().Property(x => x.IsActive).HasColumnName("IS_ACTIVE");
        modelBuilder.Entity<User>().Property(x => x.IsDeleted).HasColumnName("IS_DELETED");
        modelBuilder.Entity<User>().Property(x => x.Role).HasColumnName("ROLE");
        modelBuilder.Entity<User>().Property(x => x.Address).HasColumnName("ADDRESS");

        modelBuilder.Entity<Category>().Property(x => x.Id).HasColumnName("ID");
        modelBuilder.Entity<Category>().Property(x => x.CreatedDate).HasColumnName("CREATED_DATE");
        modelBuilder.Entity<Category>().Property(x => x.UpdatedDate).HasColumnName("UPDATED_DATE");
        modelBuilder.Entity<Category>().Property(x => x.IsActive).HasColumnName("IS_ACTIVE");
        modelBuilder.Entity<Category>().Property(x => x.IsDeleted).HasColumnName("IS_DELETED");
        modelBuilder.Entity<Topping>().Property(x => x.Id).HasColumnName("ID");
        modelBuilder.Entity<Topping>().Property(x => x.CreatedDate).HasColumnName("CREATED_DATE");
        modelBuilder.Entity<Topping>().Property(x => x.UpdatedDate).HasColumnName("UPDATED_DATE");
        modelBuilder.Entity<Topping>().Property(x => x.IsAvailable).HasColumnName("IS_AVAILABLE");
        modelBuilder.Entity<Topping>().Property(x => x.IsDeleted).HasColumnName("IS_DELETED");

        modelBuilder.Entity<Drink>().Property(x => x.Id).HasColumnName("ID");
        modelBuilder.Entity<Drink>().Property(x => x.CategoryId).HasColumnName("CATEGORY_ID");
        modelBuilder.Entity<Drink>().Property(x => x.BasePrice).HasColumnName("BASE_PRICE").HasPrecision(18, 2);
        modelBuilder.Entity<Drink>().Property(x => x.CreatedDate).HasColumnName("CREATED_DATE");
        modelBuilder.Entity<Drink>().Property(x => x.UpdatedDate).HasColumnName("UPDATED_DATE");
        modelBuilder.Entity<Drink>().Property(x => x.ImageUrl).HasColumnName("IMAGE_URL");
        modelBuilder.Entity<Drink>().Property(x => x.IsAvailable).HasColumnName("IS_AVAILABLE");
        modelBuilder.Entity<Drink>().Property(x => x.IsDeleted).HasColumnName("IS_DELETED");
        modelBuilder.Entity<DrinkSize>().Property(x => x.Id).HasColumnName("ID");
        modelBuilder.Entity<DrinkSize>().Property(x => x.DrinkId).HasColumnName("DRINK_ID");
        modelBuilder.Entity<DrinkSize>().Property(x => x.SizeName).HasColumnName("SIZE_NAME");
        modelBuilder.Entity<DrinkSize>().Property(x => x.ExtraPrice).HasColumnName("EXTRA_PRICE").HasPrecision(18, 2);
        modelBuilder.Entity<DrinkSize>().Property(x => x.CreatedDate).HasColumnName("CREATED_DATE");
        modelBuilder.Entity<DrinkSize>().Property(x => x.UpdatedDate).HasColumnName("UPDATED_DATE");
        modelBuilder.Entity<DrinkSize>().Property(x => x.IsDeleted).HasColumnName("IS_DELETED");

        MapCommon(modelBuilder.Entity<DiningTable>(), ("TableName", "TABLE_NAME"), ("Status", "STATUS"), ("IsActive", "IS_ACTIVE"), ("CreatedDate", "CREATED_DATE"), ("UpdatedDate", "UPDATED_DATE"), ("IsDeleted", "IS_DELETED"));
        MapCommon(modelBuilder.Entity<CartItem>(), ("UserId", "USER_ID"), ("DrinkId", "DRINK_ID"), ("SizeName", "SIZE_NAME"), ("IceLevel", "ICE_LEVEL"), ("SugarLevel", "SUGAR_LEVEL"), ("Quantity", "QUANTITY"), ("CreatedDate", "CREATED_DATE"), ("UpdatedDate", "UPDATED_DATE"), ("IsDeleted", "IS_DELETED"));
        MapCommon(modelBuilder.Entity<CartItemTopping>(), ("CartItemId", "CART_ITEM_ID"), ("ToppingId", "TOPPING_ID"), ("CreatedDate", "CREATED_DATE"), ("UpdatedDate", "UPDATED_DATE"), ("IsDeleted", "IS_DELETED"));
        MapCommon(modelBuilder.Entity<Order>(), ("UserId", "USER_ID"), ("TableId", "TABLE_ID"), ("OrderCode", "ORDER_CODE"), ("OrderType", "ORDER_TYPE"), ("OrderDate", "ORDER_DATE"), ("TotalAmount", "TOTAL_AMOUNT"), ("VoucherId", "VOUCHER_ID"), ("VoucherCodeSnapshot", "VOUCHER_CODE_SNAPSHOT"), ("DiscountAmount", "DISCOUNT_AMOUNT"), ("Status", "STATUS"), ("PaymentMethod", "PAYMENT_METHOD"), ("PaymentStatus", "PAYMENT_STATUS"), ("ReceiverName", "RECEIVER_NAME"), ("ReceiverPhone", "RECEIVER_PHONE"), ("ShippingAddress", "SHIPPING_ADDRESS"), ("Note", "NOTE"), ("CreatedDate", "CREATED_DATE"), ("UpdatedDate", "UPDATED_DATE"), ("IsDeleted", "IS_DELETED"));
        MapCommon(modelBuilder.Entity<OrderItem>(), ("OrderId", "ORDER_ID"), ("DrinkId", "DRINK_ID"), ("DrinkNameSnapshot", "DRINK_NAME_SNAPSHOT"), ("SizeName", "SIZE_NAME"), ("IceLevel", "ICE_LEVEL"), ("SugarLevel", "SUGAR_LEVEL"), ("Note", "NOTE"), ("Quantity", "QUANTITY"), ("UnitPrice", "UNIT_PRICE"), ("CreatedDate", "CREATED_DATE"), ("UpdatedDate", "UPDATED_DATE"), ("IsDeleted", "IS_DELETED"));
        MapCommon(modelBuilder.Entity<OrderItemTopping>(), ("OrderItemId", "ORDER_ITEM_ID"), ("ToppingId", "TOPPING_ID"), ("ToppingNameSnapshot", "TOPPING_NAME_SNAPSHOT"), ("Price", "PRICE"), ("CreatedDate", "CREATED_DATE"), ("UpdatedDate", "UPDATED_DATE"), ("IsDeleted", "IS_DELETED"));
        MapCommon(modelBuilder.Entity<Expense>(), ("Title", "TITLE"), ("Category", "CATEGORY"), ("Quantity", "QUANTITY"), ("Amount", "AMOUNT"), ("ExpenseDate", "EXPENSE_DATE"), ("Note", "NOTE"));
        modelBuilder.Entity<Topping>().Property(x => x.Price).HasPrecision(18, 2);
        modelBuilder.Entity<Order>().Property(x => x.TotalAmount).HasPrecision(18, 2);
        modelBuilder.Entity<OrderItem>().Property(x => x.UnitPrice).HasPrecision(18, 2);
        modelBuilder.Entity<OrderItemTopping>().Property(x => x.Price).HasPrecision(18, 2);
        modelBuilder.Entity<Expense>().Property(x => x.Amount).HasPrecision(18, 2);
        MapCommon(modelBuilder.Entity<Banner>(), ("Title", "TITLE"), ("ImageUrl", "IMAGE_URL"), ("LinkUrl", "LINK_URL"), ("DisplayOrder", "DISPLAY_ORDER"), ("IsActive", "IS_ACTIVE"), ("StartDate", "START_DATE"), ("EndDate", "END_DATE"), ("CreatedDate", "CREATED_DATE"), ("UpdatedDate", "UPDATED_DATE"), ("IsDeleted", "IS_DELETED"));
        MapCommon(modelBuilder.Entity<Voucher>(), ("Code", "CODE"), ("Name", "NAME"), ("DiscountType", "DISCOUNT_TYPE"), ("DiscountValue", "DISCOUNT_VALUE"), ("MinimumOrderAmount", "MINIMUM_ORDER_AMOUNT"), ("MaximumDiscountAmount", "MAXIMUM_DISCOUNT_AMOUNT"), ("StartDate", "START_DATE"), ("EndDate", "END_DATE"), ("UsageLimit", "USAGE_LIMIT"), ("UsedCount", "USED_COUNT"), ("IsActive", "IS_ACTIVE"), ("CreatedDate", "CREATED_DATE"), ("UpdatedDate", "UPDATED_DATE"), ("IsDeleted", "IS_DELETED"));
        modelBuilder.Entity<Voucher>().Property(x => x.DiscountValue).HasPrecision(18, 2);
        modelBuilder.Entity<Voucher>().Property(x => x.MinimumOrderAmount).HasPrecision(18, 2);
        modelBuilder.Entity<Voucher>().Property(x => x.MaximumDiscountAmount).HasPrecision(18, 2);
        MapCommon(modelBuilder.Entity<Review>(), ("OrderId", "ORDER_ID"), ("OrderItemId", "ORDER_ITEM_ID"), ("DrinkId", "DRINK_ID"), ("UserId", "USER_ID"), ("Rating", "RATING"), ("Comment", "COMMENT"), ("CreatedDate", "CREATED_DATE"));
        MapCommon(modelBuilder.Entity<ChatConversation>(), ("CustomerId", "CUSTOMER_ID"), ("StaffId", "STAFF_ID"), ("CreatedDate", "CREATED_DATE"), ("UpdatedDate", "UPDATED_DATE"), ("IsClosed", "IS_CLOSED"));
        MapCommon(modelBuilder.Entity<ChatMessage>(), ("ConversationId", "CONVERSATION_ID"), ("SenderId", "SENDER_ID"), ("Content", "CONTENT"), ("SentAt", "SENT_AT"), ("IsRead", "IS_READ"));
        modelBuilder.Entity<ChatMessage>().Property(x => x.Id).ValueGeneratedOnAdd();
    }

    private static void Configure<TEntity>(ModelBuilder builder, string table) where TEntity : class
        => builder.Entity<TEntity>().ToTable(table);

    private static void MapCommon<TEntity>(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<TEntity> entity, params (string Property, string Column)[] mappings) where TEntity : class
    {
        entity.Property("Id").HasColumnName("ID");
        foreach (var (property, column) in mappings) entity.Property(property).HasColumnName(column);
    }
}
