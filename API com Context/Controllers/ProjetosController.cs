using Exo.WebApi.Models;
using Exo.WebApi.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;

namespace Exo.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjetosController : ControllerBase
    {
        private readonly ProjetoRepository _projetoRepository;

        // Construtor que recebe a injeção de dependência do repositório
        public ProjetosController(ProjetoRepository projetoRepository)
        {
            _projetoRepository = projetoRepository;
        }

        // Método HTTP GET para listar todos os projetos
        [HttpGet]
        public IActionResult Listar()
        {
            // Retorna o status 200 OK com a lista de projetos obtida do repositório
            return Ok(_projetoRepository.Listar());
        }

        // ... Outros métodos de CRUD (Post, Put, Delete) viriam aqui
    }
}