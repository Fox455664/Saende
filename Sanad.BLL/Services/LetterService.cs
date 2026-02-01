using Microsoft.EntityFrameworkCore;
using Sanad.BLL.Interfaces;
using Sanad.Core.DTOs;
using Sanad.DAL.Context;
using Sanad.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Sanad.BLL.Services
{
    public class LetterService : ILetterService
    {
        private readonly SanadDbContext _context;

        public LetterService(SanadDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResponse<LetterDto>> GetLettersAsync(int pageNumber, int pageSize)
        {
            var query = _context.Letters.AsQueryable();

            var totalRecords = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);

            var letters = await query
                .OrderBy(l => l.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(l => new LetterDto
                {
                    Id = l.Id,
                    Letter = l.LetterChar,
                    ImageUrl = l.ImageUrl
                })
                .ToListAsync();

            return new PagedResponse<LetterDto>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalRecords = totalRecords,
                TotalPages = totalPages,
                Data = letters
            };
        }
    }


}
