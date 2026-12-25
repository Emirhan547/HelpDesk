using HelpDesk.Entities.Concrete;
using HelpDesk.Entities.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace HelpDesk.DataAccess.Context;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options): IdentityDbContext<AppUser>(options)
{
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Ticket>()
        .HasOne(t => t.CreatedByUser)
        .WithMany(u => u.CreatedTickets)
        .HasForeignKey(t => t.CreatedByUserId)
        .OnDelete(DeleteBehavior.Restrict);

        // Ticket - AppUser: Atanan kullanıcı ilişkisi
        builder.Entity<Ticket>()
            .HasOne(t => t.AssignedToUser)
            .WithMany(u => u.AssignedTickets)
            .HasForeignKey(t => t.AssignedToUserId)
            .OnDelete(DeleteBehavior.Restrict);

        foreach (var entityType in builder.Model.GetEntityTypes())
        {
            if (typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
            {

                builder.Entity(entityType.ClrType)
                    .HasQueryFilter(ConvertToDeleteFilter(entityType.ClrType));
            }
        }


    }

    private static LambdaExpression ConvertToDeleteFilter(Type type)
    {
        var parameter = Expression.Parameter(type, "e");
        var property = Expression.Property(Expression.Convert(parameter, typeof(BaseEntity)), "IsDeleted");
        var notDeleted = Expression.Not(property);
        return Expression.Lambda(notDeleted, parameter);
    }
    public DbSet<Ticket> Tickets { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<TicketComment> TicketComments { get; set; }
    public DbSet<TicketHistory> TicketHistories { get; set; }
}
