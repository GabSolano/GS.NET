using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SafeShelter.Api.Data;
using SafeShelter.Api.DTOs;
using SafeShelter.Api.Models;

namespace SafeShelter.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class EmergenciasController : ControllerBase
{
    private readonly AppDbContext _context;

    public EmergenciasController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> ReceberSos([FromBody] SosPayloadDto payload)
    {
        var dispositivo = await _context.Dispositivos
            .FirstOrDefaultAsync(d => d.MacAddress == payload.IdDispositivo);

        if (dispositivo == null)
            return NotFound(new { Mensagem = "Dispositivo não encontrado." });

        var novoLog = new SosLog
        {
            TipoAlerta = payload.TipoAlerta,
            Latitude = payload.Latitude,
            Longitude = payload.Longitude,
            Timestamp = payload.Timestamp,
            Status = "PENDENTE",
            DispositivoId = dispositivo.Id
        };

        _context.SosLogs.Add(novoLog);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAtivas), new { id = novoLog.Id }, novoLog);
    }

    [HttpGet("ativas")]
    public async Task<IActionResult> GetAtivas()
    {
        var ativas = await _context.SosLogs
            .Include(s => s.Dispositivo)
            .Where(s => s.Status == "PENDENTE" || s.Status == "ALERTA_CRITICO")
            .ToListAsync();

        return Ok(ativas);
    }

    [HttpPut("{id}/status")]
    public async Task<IActionResult> AtualizarStatus(int id, [FromBody] UpdateStatusDto dto)
    {
        var log = await _context.SosLogs.FindAsync(id);

        if (log == null)
            return NotFound(new { Mensagem = "Emergência não encontrada." });

        log.Status = dto.NovoStatus;
        await _context.SaveChangesAsync();

        return Ok(new { Mensagem = "Status atualizado com sucesso.", Status = log.Status });
    }

    [HttpPost("setup-teste")]
    public async Task<IActionResult> SetupTeste()
    {
        var dispositivoExistente = await _context.Dispositivos
            .FirstOrDefaultAsync(d => d.MacAddress == "ESP32-RM551234");

        if (dispositivoExistente != null)
            return Ok(new { Mensagem = "O dispositivo já está cadastrado! Pode ir testar o SOS de emergência no Postman." });

        var comunidade = new Comunidade { Nome = "Comunidade Teste", PoligonoGeografico = "Coordenadas X" };
        _context.Comunidades.Add(comunidade);
        await _context.SaveChangesAsync();

        var dispositivo = new Dispositivo
        {
            MacAddress = "ESP32-RM551234",
            PerfilResponsavel = "Defesa Civil",
            ComunidadeId = comunidade.Id
        };
        _context.Dispositivos.Add(dispositivo);
        await _context.SaveChangesAsync();

        return Ok(new { Mensagem = "Banco populado! Dispositivo ESP32-RM551234 cadastrado com sucesso." });
    }
} 