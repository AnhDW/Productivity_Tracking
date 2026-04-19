using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WebServerBL.Entities;

namespace WebServerBL.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public DbSet<ApplicationUser> Users {  get; set; }
        public DbSet<Factory> Factories { get; set; }
        public DbSet<Enterprise> Enterprises { get; set; }
        public DbSet<Line> Lines { get; set; }
        public DbSet<Cluster> Clusters { get; set; }
        public DbSet<Detail> Details { get; set; }
        public DbSet<ClusterDiagram> ClusterDiagrams { get; set; }
        public DbSet<ClusterDiagramDetail> ClusterDiagramDetails { get; set; }
        public DbSet<TrackOutput> TrackOutputs { get; set; }
        public DbSet<ButtonPressHistory> ButtonPressHistories { get; set; }
        public DbSet<OutputBox> OutputBoxes { get; set; }
        public DbSet<TimeColumn> TimeColumns { get; set; }
        public DbSet<LightBox> LightBoxes { get; set; }
        public DbSet<LightSignal> LightSignals { get; set; }
        public DbSet<RecordLightSignal> RecordLightsSignals { get; set; }
        public DbSet<LightsSignalsHistory> LightsSignalsHistories { get; set; }
        public DbSet<UserLine> UserLines { get; set; }
        public DbSet<ColorOfProportion> ColorOfProportions { get; set; }
        public DbSet<ProductionPlan> ProductionPlans { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Feedback> Feedbacks { get; set; }
        public DbSet<RemoteLine> RemoteLines { get; set; }
        public DbSet<Worker> Workers { get; set; }
        public DbSet<Cache> Caches { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {

            base.OnModelCreating(builder);

            builder.Entity<ApplicationUser>()
                .HasMany(x => x.TrackOutputs)
                .WithOne(x => x.Manager)
                .HasForeignKey(x => x.UserId);

            builder.Entity<Factory>()
                .HasMany(x => x.Enterprises)
                .WithOne(x => x.Factory)
                .HasForeignKey(x => x.FactoryId);

            builder.Entity<Enterprise>()
                .HasMany(x => x.Lines)
                .WithOne(x => x.Enterprise)
                .HasForeignKey(x => x.EnterpriseId);

            builder.Entity<Line>()
                .HasMany(x => x.Clusters)
                .WithOne(x => x.Line)
                .HasForeignKey(x => x.LineId);

            builder.Entity<Line>()
                .HasMany(x => x.Users)
                .WithOne(x => x.Line)
                .HasForeignKey(x => x.LineId);

            builder.Entity<Line>()
                .HasMany(x=>x.TimeColumns)
                .WithOne(x=>x.Line)
                .HasForeignKey(x=>x.LineId);

            builder.Entity<Cluster>()
                .HasMany(x => x.ClusterDiagrams)
                .WithOne(x => x.Cluster)
                .HasForeignKey(x => x.ClusterId);

            builder.Entity<Cluster>()
                .HasMany(x => x.TrackOutputs)
                .WithOne(x => x.Cluster)
                .HasForeignKey(x => x.ClusterId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<Cluster>()
                .HasMany(x=>x.LightBoxes)
                .WithOne(x => x.Cluster)
                .HasForeignKey(x=>x.ClusterId);

            builder.Entity<Detail>()
                .HasMany(x => x.ClusterDiagramDetails)
                .WithOne(x => x.Detail)
                .HasForeignKey(x => x.DetailId);

            builder.Entity<Detail>()
                .HasMany(x => x.TrackOutputs)
                .WithOne(x => x.Detail)
                .HasForeignKey(x => x.DetailId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<ClusterDiagram>()
                .HasMany(x => x.ClusterDiagramDetails)
                .WithOne(x => x.ClusterDiagram)
                .HasForeignKey(x => x.ClusterDiagramId);

            builder.Entity<TrackOutput>()
                .HasMany(x => x.ButtonPressHistory)
                .WithOne(x => x.TrackOutput)
                .HasForeignKey(x => x.TrackOutputId);
                //.OnDelete(DeleteBehavior.Restrict);

            builder.Entity<TrackOutput>()
                .HasMany(x => x.Feedbacks)
                .WithOne(x => x.TrackOutput)
                .HasForeignKey(x => x.TrackOutputId);
            
            builder.Entity<OutputBox>()
                .HasKey(x=>x.DeviceCode);

            builder.Entity<OutputBox>()
                .HasOne(x => x.Line)
                .WithMany(x => x.OutputBoxes)
                .HasForeignKey(x=>x.LineId);

            builder.Entity<LightBox>()
                .HasKey(x => x.IpDevice);

            builder.Entity<RecordLightSignal>()
                .HasKey(x => new { x.DeviceIp, x.LightSignalId });

            builder.Entity<LightBox>()
                .HasMany(x=>x.RecordLightSignals)
                .WithOne(x=>x.LightBox)
                .HasForeignKey(x=>x.DeviceIp);

            builder.Entity<LightBox>()
                .HasMany(x => x.LightsSignalsHistories)
                .WithOne(x => x.LightBox)
                .HasForeignKey(x => x.DeviceIp);

            builder.Entity<LightSignal>()
                .HasMany(x => x.RecordLightSignals)
                .WithOne(x => x.LightSignal)
                .HasForeignKey(x => x.LightSignalId);

            builder.Entity<LightSignal>()
                .HasMany(x => x.LightsSignalsHistories)
                .WithOne(x => x.LightSignal)
                .HasForeignKey(x => x.LightSignalId);

            builder.Entity<UserLine>()
                .HasOne(x=>x.User)
                .WithMany(x=>x.UserLines)
                .HasForeignKey(x=>x.UserId);

            builder.Entity<UserLine>()
                .HasOne(x => x.Line)
                .WithMany(x => x.UserLines)
                .HasForeignKey(x => x.LineId);

            builder.Entity<Category>()
                .HasMany(x => x.Products)
                .WithOne(x => x.Category)
                .HasForeignKey(x => x.CategoryId);

            builder.Entity<Customer>()
                .HasMany(x => x.Orders)
                .WithOne(x => x.Customer)
                .HasForeignKey(x => x.CustomerId);

            builder.Entity<Product>()
                .HasMany(x => x.Orders)
                .WithOne(x => x.Product)
                .HasForeignKey(x => x.ProductId);

            builder.Entity<ProductionPlan>()
                .HasKey(x => new { x.TrackOutputId, x.OrderId });

            builder.Entity<ProductionPlan>()
                .HasOne(x=>x.TrackOutput)
                .WithMany(x=>x.ProductionPlans)
                .HasForeignKey(x=>x.TrackOutputId);

            builder.Entity<Order>()
                .HasMany(x => x.ProductionPlans)
                .WithOne(x => x.Order)
                .HasForeignKey(x => x.OrderId);

            builder.Entity<Feedback>()
                .HasOne(x => x.User)
                .WithMany(x => x.Feedbacks)
                .HasForeignKey(x => x.UserId);

            builder.Entity<RemoteLine>()
                .HasKey(x=>x.Ip);

            builder.Entity<Worker>()
                .HasMany(x => x.TrackOutputs)
                .WithOne(x => x.Worker)
                .HasForeignKey(x => x.WorkerId);

            builder.Entity<Cache>()
                .HasKey(x => x.Key);
        }

        public void ConfigureDynamicTable(string tableName)
        {
            ModelBuilder modelBuilder = new ModelBuilder();
            modelBuilder.Entity<ButtonPressHistory>().ToTable(tableName);
        }
    }
}
