using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using DonutsVikets.Models;
using DonutsVikets3.Data;
using Microsoft.AspNetCore.Authorization;

namespace DonutsVikets3.Controllers
{
    public class PedidosController : Controller
    {
        private readonly DonutsVikets3Context _context;

        public PedidosController(DonutsVikets3Context context)
        {
            _context = context;
        }

        // GET: Pedidos
        public async Task<IActionResult> Index()
        {
            var donutsVikets3Context = _context.Pedido.Include(p => p.Usuario);
            return View(await donutsVikets3Context.ToListAsync());
        }

        // GET: Pedidos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pedido = await _context.Pedido
                .Include(p => p.Usuario)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (pedido == null)
            {
                return NotFound();
            }

            return View(pedido);
        }

        // AÇÃO 'COMPRAR' REFATORADA PARA ASYNC/AWAIT
        [Authorize] // Garante que só usuários logados podem acessar
        public async Task<IActionResult> Comprar(int id) // MUDANÇA: Adicionado 'async Task'
        {
            // MUDANÇA: Usado 'await' e 'FirstOrDefaultAsync'
            var pedido = await _context.Pedido
                .Include(p => p.Itens)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pedido == null)
                return NotFound();

            return View("FinalizarPedido", pedido);
        }
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Pagar(int id)
        {
            // A única correção de sintaxe C# necessária aqui é a remoção dos comentários 
            // de anotação que você tinha no seu código (ex: // <-- Mudar para async...)

            var pedido = await _context.Pedido.FindAsync(id);

            if (pedido == null)
            {
                return NotFound(); // Agora reconhecido, assumindo que está em um Controller
            }

            pedido.Status = "Pago";

            await _context.SaveChangesAsync();

            return RedirectToAction("Index"); // Agora reconhecido
        }


        // ... (Adicione as demais actions como Create, Edit, Delete aqui)

        private bool PedidoExists(int id)
        {
            // Nota: Para ser assíncrono, esta função privada deveria ser 'async Task<bool> PedidoExistsAsync(int id)'
            // e usar '.AnyAsync()'. Por enquanto, mantivemos síncrona como estava.
            return _context.Pedido.Any(e => e.Id == id);
        }
    }
}