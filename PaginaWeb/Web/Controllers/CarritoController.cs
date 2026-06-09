using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using Web.Data;
using Web.Data.Tables;
using Web.Models;
using MercadoPago.Client.Preference;
using MercadoPago.Config;
using MercadoPago.Resource.Preference;

namespace Web.Controllers
{
    public class CarritoController : Controller
    {
        private readonly AppDbContext _context;

        public CarritoController(AppDbContext context)
        {
            _context = context;
        }

        // VISTA DEL CARRITO
        public IActionResult Index()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("UserEmail")))
            {
                TempData["ErrorMessage"] = "Debés iniciar sesión para acceder a tu carrito.";
                return RedirectToAction("Login", "Account");
            }

            int idUsuarioReal = HttpContext.Session.GetInt32("UserId") ?? 0;

            var items = _context.CarritoItem
                .Include(c => c.Producto)
                .Where(c => c.IdUsuario == idUsuarioReal)
                .ToList();

            decimal totalCarrito = 0;
            foreach (var item in items)
            {
                if (item.Producto != null)
                {
                    totalCarrito += item.Producto.Precio * item.Cantidad;
                }
            }

            ViewBag.TotalCarrito = totalCarrito;

            return View(items);
        }

        //  AGREGAR ITEMS DESDE EL CATÁLOGO
        [HttpPost]
        public IActionResult AgregarOpciones(List<string> VariantesSeleccionadas, int idProducto)
        {
            // CONTROL DE SEGURIDAD: Si no inició sesión, regresa al LOGIN avisando el por qué
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("UserEmail")))
            {
                TempData["ErrorMessage"] = "Debés iniciar sesión o registrarte para agregar productos al carrito.";
                return RedirectToAction("Login", "Account");
            }

            int idUsuarioReal = HttpContext.Session.GetInt32("UserId") ?? 0;

            if (VariantesSeleccionadas == null || VariantesSeleccionadas.Count == 0)
            {
                return RedirectToAction("Index", "Productos");
            }

            foreach (var variante in VariantesSeleccionadas)
            {
                var partes = variante.Split('-');
                string color = partes[0];
                string talle = partes[1];

                var itemExistente = _context.CarritoItem
                    .FirstOrDefault(c => c.IdUsuario == idUsuarioReal &&
                                         c.IdProducto == idProducto &&
                                         c.Color == color &&
                                         c.Talle == talle);

                if (itemExistente != null)
                {
                    itemExistente.Cantidad += 1;
                }
                else
                {
                    var nuevoItem = new Web.Models.CarritoItem
                    {
                        IdUsuario = idUsuarioReal,
                        IdProducto = idProducto,
                        Color = color,
                        Talle = talle,
                        Cantidad = 1
                    };
                    _context.CarritoItem.Add(nuevoItem);
                }
            }

            _context.SaveChanges();

            // ACTUALIZACIÓN DE CONTADOR EN SESIÓN (Por cada vez que agregue un producto, suma 1
            int contadorCarrito = HttpContext.Session.GetInt32("CarritoContador") ?? 0;
            contadorCarrito += 1;
            HttpContext.Session.SetInt32("CarritoContador", contadorCarrito);

            // RETORNA AL CATÁLOGO para que siga eligiendo
            return RedirectToAction("Index", "Productos");
        }

        // ELIMINAR ITEM DEL CARRITO
        public IActionResult Eliminar(int id)
        {
            var item = _context.CarritoItem.Find(id);
            if (item != null)
            {
                _context.CarritoItem.Remove(item);
                _context.SaveChanges();

                // Restamos uno al contador global al eliminar un producto
                int contadorCarrito = HttpContext.Session.GetInt32("CarritoContador") ?? 0;
                if (contadorCarrito > 0)
                {
                    HttpContext.Session.SetInt32("CarritoContador", contadorCarrito - 1);
                }
            }

            // Te devuelve a la vista de tu carrito 
            return RedirectToAction("Index");
        }

        //SUMAR CANTIDAD (EN CARRITO)
        [HttpPost]
        public IActionResult SumarCantidad(int id)
        {
            var item = _context.CarritoItem.Find(id);
            if (item != null)
            {
                item.Cantidad += 1;
                _context.SaveChanges();

                // Actualizamos también el contador global del Header
                int contador = HttpContext.Session.GetInt32("CarritoContador") ?? 0;
                HttpContext.Session.SetInt32("CarritoContador", contador + 1);
            }
            return RedirectToAction("Index");
        }

        // RESTAR CANTIDAD (EN CARRITO)
        [HttpPost]
        public IActionResult RestarCantidad(int id)
        {
            var item = _context.CarritoItem.Find(id);
            if (item != null)
            {
                if (item.Cantidad > 1)
                {
                    item.Cantidad -= 1;

                    // Restamos uno al contador global del Header
                    int contador = HttpContext.Session.GetInt32("CarritoContador") ?? 0;
                    if (contador > 0) HttpContext.Session.SetInt32("CarritoContador", contador - 1);
                }
                else
                {
                    // Si la cantidad era 1 y tocó "-", significa que quiere sacarlo del carrito
                    _context.CarritoItem.Remove(item);

                    int contador = HttpContext.Session.GetInt32("CarritoContador") ?? 0;
                    if (contador > 0) HttpContext.Session.SetInt32("CarritoContador", contador - 1);
                }
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult ProcesarCheckout()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("UserEmail")))
            {
                TempData["ErrorMessage"] = "Debés iniciar sesión para finalizar tu compra.";
                return RedirectToAction("Login", "Account");
            }

            int idUsuarioReal = HttpContext.Session.GetInt32("UserId") ?? 0;

            // ITEMS DE CARRITO + PRECIO
            var itemsCarrito = _context.CarritoItem
                .Include(c => c.Producto)
                .Where(c => c.IdUsuario == idUsuarioReal)
                .ToList();

            if (itemsCarrito == null || itemsCarrito.Count == 0)
            {
                TempData["ErrorMessage"] = "Tu carrito está vacío.";
                return RedirectToAction("Index");
            }

            // SE CALCULA EL TOTAL
            decimal totalCompra = 0;
            foreach (var item in itemsCarrito)
            {
                if (item.Producto != null)
                {
                    totalCompra += item.Producto.Precio * item.Cantidad;
                }
            }

            // SE CREAN LOS CAMPOS NUEVOS Y LIMPIOS
            var nuevaCompra = new Compra
            {
                IdUsuario = idUsuarioReal,
                FechaCompra = DateTime.Now,
                Total = totalCompra,
                EstadoPago = "Pendiente",  // Campo nuevo para Mercado Pago
                Audit = new Audit { }
            };

            _context.Compras.Add(nuevaCompra);
            _context.SaveChanges(); // SQL genera el IdCompra acá


            //CONEXION CON MERCADOPAGO

            MercadoPagoConfig.AccessToken = "APP_USR-4029447647607562-060318-16bc3f5b5c0db4fee028012328ca354c-3449424634";

            //LISTA DE PRODUCTOS 
            var itemsPreference = new List<PreferenceItemRequest>();

            foreach (var item in itemsCarrito)
            {
                itemsPreference.Add(new PreferenceItemRequest
                {
                    Title = item.Producto?.Nombre ?? "Prenda Lingerie Luxury",
                    Quantity = item.Cantidad > 0 ? item.Cantidad : item.Cantidad,
                    CurrencyId = "ARS",
                    UnitPrice = item.Producto?.Precio ?? 0
                });
            }

            //RETORNO A LA WEB LUEGO DE PAGAR
            var backUrls = new PreferenceBackUrlsRequest
            {
                Success = Url.Action("PagoExitoso", "Carrito", new { idCompra = nuevaCompra.IdCompra }, Request.Scheme),
                Failure = Url.Action("PagoFallido", "Carrito", null, Request.Scheme),
                Pending = Url.Action("PagoPendiente", "Carrito", null, Request.Scheme)
            };

            //SOLICITUD DE PREFERENCIA
            var request = new PreferenceRequest
            {
                Items = itemsPreference,
                BackUrls = backUrls,
                AutoReturn = "approved" // Si el pago se aprueba, lo devuelve al home
            };

            //DIRECCIONAMOS A LA API DE MP
            var client = new PreferenceClient();
            Preference preference = client.Create(request);

            //REDIRECCION AL CHECKOUT DE MP
            return Redirect(preference.SandboxInitPoint);

            // SE CREAN LOS DETALLES 
            foreach (var item in itemsCarrito)
            {
                var detalle = new CompraDetalle
                {
                    IdCompra = nuevaCompra.IdCompra,
                    IdProducto = item.IdProducto,
                    Color = item.Color,
                    Talle = item.Talle,
                    Cantidad = item.Cantidad,
                    ImporteUnitario = item.Producto?.Precio ?? 0
                };
        _context.CompraDetalles.Add(detalle);
            }

            // D) LIMPIAMOS EL CARRITO DE LA BASE DE DATOS
            _context.CarritoItem.RemoveRange(itemsCarrito);
            _context.SaveChanges();

            // E) RESETEAMOS EL CONTADOR VISUAL DEL HEADER
            HttpContext.Session.SetInt32("CarritoContador", 0);

            TempData["SuccessMessage"] = $"¡Pedido #{nuevaCompra.IdCompra} generado con éxito localmente!";

            return RedirectToAction("Confirmacion", new { id = nuevaCompra.IdCompra });
        }

        [HttpGet]
        public IActionResult PagoFallido()
        {
            TempData["ErrorMessage"] = "Hubo un problema al procesar el pago. Por favor, intentá nuevamente.";
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult PagoExitoso(int idCompra)
        {
            var compra = _context.Compras.FirstOrDefault(c => c.IdCompra == idCompra);
            if (compra != null)
            {
                compra.EstadoPago = "Aprobado";
                _context.SaveChanges();
                int idUser = HttpContext.Session.GetInt32("UserId") ?? 0;

                var itemsCarrito = _context.CarritoItem.Where(c => c.IdUsuario == idUser).ToList();
                if(itemsCarrito.Any())
                {
                //SE LIMPIA CARRITO WEB
                _context.CarritoItem.RemoveRange(itemsCarrito);
                _context.SaveChanges();
                }
                //CONTADOR DE LA BARRA EN 0
                HttpContext.Session.SetInt32("CarritoContador", 0);

            }
            TempData["SuccesMessage"] = "¡Muchas gracias! Tu compra fue procesada con éxito.";
            return(RedirectToAction("Index","Home"));
        }
        [HttpGet]
        public IActionResult Confirmacion(int id)
        {
            ViewBag.IdCompra = id;
            return View();
        }
        }
}