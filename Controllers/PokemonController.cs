using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using server.Data;
using server.Models;

namespace server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PokemonController : ControllerBase
    {
        private readonly AppDbContext _appDbContext;

        public PokemonController(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        [HttpGet]
        public async Task<IActionResult> GetPokemons()
        {
            var pokemons = await _appDbContext.Pokemons.ToListAsync();
            return Ok(pokemons);
        }

        [HttpPost]
        public async Task<IActionResult> AddPokemon(Pokemon pokemon)
        {
            _appDbContext.Pokemons.Add(pokemon);
            await _appDbContext.SaveChangesAsync();
            return Ok(pokemon);
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePokemon(int id)
        {
            var pokemon = await _appDbContext.Pokemons.FindAsync(id);
            if (pokemon == null)
                return NotFound();

            _appDbContext.Pokemons.Remove(pokemon);
            await _appDbContext.SaveChangesAsync();
            return NoContent();
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePokemon(int id, Pokemon updatedPokemon)
        {
            var pokemon = await _appDbContext.Pokemons.FindAsync(id);
            if (pokemon == null)
                return NotFound();

            pokemon.Nome = updatedPokemon.Nome;
            pokemon.Tipo = updatedPokemon.Tipo;
            pokemon.FotoPokemon = updatedPokemon.FotoPokemon;

            await _appDbContext.SaveChangesAsync();
            return Ok(pokemon);
        }
    }
}