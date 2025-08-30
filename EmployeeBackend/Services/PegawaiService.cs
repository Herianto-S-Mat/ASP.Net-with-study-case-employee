using EmployeeBackend.Interfaces;
using EmployeeBackend.Interfaces.Services;
using EmployeeBackend.Models;
using EmployeeBackend.DTOs;
using EmployeeBackend.Utils;

namespace EmployeeBackend.Services;

public class PegawaiService : IPegawaiService
{
    private readonly IPegawaiRepository _pegawaiRepository;
    private readonly ICabangRepository _cabangRepository;
    private readonly IJabatanRepository _jabatanRepository;

    public PegawaiService(IPegawaiRepository pegawaiRepository, ICabangRepository cabangRepository, IJabatanRepository jabatanRepository)
    {
        _pegawaiRepository = pegawaiRepository;
        _cabangRepository = cabangRepository;
        _jabatanRepository = jabatanRepository;
    }

    public async Task<IEnumerable<PegawaiResponseDto>> GetAllPegawaisAsync()
    {
        var pegawais = await _pegawaiRepository.GetAllAsync(); // This already includes Cabang and Jabatan
        return pegawais.Select(p => new PegawaiResponseDto
        {
            Kode = p.Kode,
            Nama = p.Nama,
            Cabang = new CabangResponseDto
            {
                Kode = p.Cabang.Kode,
                Nama = p.Cabang.Nama,
                Alamat = p.Cabang.Alamat,
                NomorTelepon = p.Cabang.NomorTelepon
            },
            Jabatan = new JabatanResponseDto
            {
                Kode = p.Jabatan.Kode,
                Nama = p.Jabatan.Nama,
                Deskripsi = p.Jabatan.Deskripsi
            },
            TanggalMulaiKontrak = p.TanggalMulaiKontrak,
            TanggalHabisKontrak = p.TanggalHabisKontrak
        });
    }

    public async Task<PegawaiResponseDto?> GetPegawaiByIdAsync(string id)
    {
        var pegawai = await _pegawaiRepository.GetByIdAsync(id); // This already includes Cabang and Jabatan
        if (pegawai == null) return null;

        return new PegawaiResponseDto
        {
            Kode = pegawai.Kode,
            Nama = pegawai.Nama,
            Cabang = new CabangResponseDto
            {
                Kode = pegawai.Cabang.Kode,
                Nama = pegawai.Cabang.Nama,
                Alamat = pegawai.Cabang.Alamat,
                NomorTelepon = pegawai.Cabang.NomorTelepon
            },
            Jabatan = new JabatanResponseDto
            {
                Kode = pegawai.Jabatan.Kode,
                Nama = pegawai.Jabatan.Nama,
                Deskripsi = pegawai.Jabatan.Deskripsi
            },
            TanggalMulaiKontrak = pegawai.TanggalMulaiKontrak,
            TanggalHabisKontrak = pegawai.TanggalHabisKontrak
        };
    }

    public async Task<PegawaiResponseDto> CreatePegawaiAsync(PegawaiRequestDto pegawaiRequestDto)
    {
        var pegawai = new Pegawai
        {
            Kode = IdGenerator.GenerateId("PGW-", 5), // Generate ID
            Nama = pegawaiRequestDto.Nama,
            KodeCabang = pegawaiRequestDto.KodeCabang,
            KodeJabatan = pegawaiRequestDto.KodeJabatan,
            TanggalMulaiKontrak = pegawaiRequestDto.TanggalMulaiKontrak,
            TanggalHabisKontrak = pegawaiRequestDto.TanggalHabisKontrak
        };

        await _pegawaiRepository.AddAsync(pegawai);
        await _pegawaiRepository.SaveChangesAsync();

        // Retrieve the newly created pegawai with its related entities to populate the response DTO
        var createdPegawaiWithDetails = await _pegawaiRepository.GetByIdAsync(pegawai.Kode);

        if (createdPegawaiWithDetails == null)
        {
            throw new InvalidOperationException("Newly created Pegawai could not be retrieved.");
        }

        return new PegawaiResponseDto
        {
            Kode = createdPegawaiWithDetails.Kode,
            Nama = createdPegawaiWithDetails.Nama,
            Cabang = new CabangResponseDto
            {
                Kode = createdPegawaiWithDetails.Cabang.Kode,
                Nama = createdPegawaiWithDetails.Cabang.Nama,
                Alamat = createdPegawaiWithDetails.Cabang.Alamat,
                NomorTelepon = createdPegawaiWithDetails.Cabang.NomorTelepon
            },
            Jabatan = new JabatanResponseDto
            {
                Kode = createdPegawaiWithDetails.Jabatan.Kode,
                Nama = createdPegawaiWithDetails.Jabatan.Nama,
                Deskripsi = createdPegawaiWithDetails.Jabatan.Deskripsi
            },
            TanggalMulaiKontrak = createdPegawaiWithDetails.TanggalMulaiKontrak,
            TanggalHabisKontrak = createdPegawaiWithDetails.TanggalHabisKontrak
        };
    }

    public async Task<PegawaiResponseDto> UpdatePegawaiAsync(string id, PegawaiRequestDto pegawaiRequestDto)
    {
        var existingPegawai = await _pegawaiRepository.GetByIdAsync(id);
        if (existingPegawai == null) throw new Exception("Pegawai not found");
        Console.WriteLine("Hello 1, " + existingPegawai.KodeCabang + "xscsdcsdc" );

        Console.WriteLine("kode, " + existingPegawai.Kode + "xscsdcsdc" );
        Console.WriteLine("nama, " + existingPegawai.Nama + "xscsdcsdc" );
        Console.WriteLine("TanggalMulai, " + existingPegawai.TanggalMulaiKontrak + "xscsdcsdc" );
        Console.WriteLine("TanggalHabis, " + existingPegawai.TanggalHabisKontrak + "xscsdcsdc" );

        Console.WriteLine("samakah? " + existingPegawai.KodeCabang + " | " + pegawaiRequestDto.KodeCabang );
        if (existingPegawai.KodeCabang != pegawaiRequestDto.KodeCabang)
        {
            var cabang = await _cabangRepository.GetByIdAsync(pegawaiRequestDto.KodeCabang);
            Console.WriteLine("cabang, " + cabang  );
            if (cabang == null) throw new Exception("Cabang not found");
            Console.WriteLine(cabang.Nama);
            existingPegawai.KodeCabang = pegawaiRequestDto.KodeCabang;
        }
        Console.WriteLine("Hello 2, " + existingPegawai.KodeJabatan + "xscsdcsdc" );
        if (existingPegawai.KodeJabatan != pegawaiRequestDto.KodeJabatan)
        {
            var jabatan = await _jabatanRepository.GetByIdAsync(pegawaiRequestDto.KodeJabatan);
            Console.WriteLine("jabatan, " + jabatan);
            if (jabatan == null) throw new Exception("Jabatan not found");
            Console.WriteLine(jabatan.Nama);
            existingPegawai.KodeJabatan = pegawaiRequestDto.KodeJabatan;
        }

        Console.WriteLine("Hello 3, ");
        existingPegawai.Nama = pegawaiRequestDto.Nama;
        existingPegawai.TanggalMulaiKontrak = pegawaiRequestDto.TanggalMulaiKontrak;
        existingPegawai.TanggalHabisKontrak = pegawaiRequestDto.TanggalHabisKontrak;


        _pegawaiRepository.Update(existingPegawai);

        Console.WriteLine("Hello 4, ");
        Console.WriteLine(existingPegawai);
        var exists = await _pegawaiRepository.ExistsByNameAsync(pegawaiRequestDto.Nama, id);
        if (exists) throw new Exception($"Pegawai dengan nama {pegawaiRequestDto.Nama} sudah ada.");

        await _pegawaiRepository.SaveChangesAsync();
        
        Console.WriteLine("Hello 5, ");


        return new PegawaiResponseDto
        {
            Cabang = new CabangResponseDto
            {
                Kode = existingPegawai.Cabang.Kode,
                Nama = existingPegawai.Cabang.Nama,
                Alamat = existingPegawai.Cabang.Alamat,
                NomorTelepon = existingPegawai.Cabang.NomorTelepon
            },
            Jabatan = new JabatanResponseDto
            {
                Kode = existingPegawai.Jabatan.Kode,
                Nama = existingPegawai.Jabatan.Nama,
                Deskripsi = existingPegawai.Jabatan.Deskripsi
            },
            Nama = existingPegawai.Nama,
            TanggalMulaiKontrak = existingPegawai.TanggalMulaiKontrak,
            TanggalHabisKontrak = existingPegawai.TanggalHabisKontrak,
            Kode = existingPegawai.Kode
        };
    }

    public async Task<bool> DeletePegawaiAsync(string id)
    {
        var existingPegawai = await _pegawaiRepository.GetByIdAsync(id);
        if (existingPegawai == null) return false;

        _pegawaiRepository.Delete(existingPegawai);
        await _pegawaiRepository.SaveChangesAsync();
        return true;
    }

}
