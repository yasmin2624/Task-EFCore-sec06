using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task__EFCore_sec06.Data.Models;

namespace Task__EFCore_sec06.Data.Configurations
{
    public class BookLoanConfiguration : IEntityTypeConfiguration<BookLoan>
    {
        public void Configure(EntityTypeBuilder<BookLoan> builder)
        {
            builder.HasKey(bl => bl.LoanId);
            builder.Property(bl => bl.LoanDate).IsRequired();


            builder.HasOne(bl => bl.Book)
            .WithMany(b => b.BookLoans)
            .HasForeignKey(bl => bl.BookId)
            .OnDelete(DeleteBehavior.Cascade);


            builder.HasOne(bl => bl.Student)
            .WithMany(s => s.BookLoans)
            .HasForeignKey(bl => bl.StudentId)
            .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
