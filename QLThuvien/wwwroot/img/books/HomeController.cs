[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Create(DanhMucSachInput input)
{
    if (!ModelState.IsValid) return View(input);

    var entity = new DanhMucSach
    {
        TenSach = input.TenSach!,
        TacGia = input.TacGia,
        DonGia = input.DonGia ?? 0,
        SLTon = input.SLTon ?? 0,
        NhomSachId = input.NhomSach_Id
    };

    // xử lý file
    if (input.AnhBiaFile != null && input.AnhBiaFile.Length > 0)
    {
        var uploads = Path.Combine(_env.WebRootPath, "img", "books");
        Directory.CreateDirectory(uploads);

        var fileName = $"{Guid.NewGuid()}{Path.GetExtension(input.AnhBiaFile.FileName)}";
        var fullPath = Path.Combine(uploads, fileName);

        using (var stream = System.IO.File.Create(fullPath))
        {
            await input.AnhBiaFile.CopyToAsync(stream);
        }

        entity.AnhBiaUrl = $"/img/books/{fileName}";
    }

    _context.Add(entity);
    await _context.SaveChangesAsync();
    return RedirectToAction(nameof(Index));
}
