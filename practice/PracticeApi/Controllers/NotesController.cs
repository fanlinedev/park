using Microsoft.AspNetCore.Mvc;
namespace PracticeApi.Controllers;

public class Note
{
    public int Id { get; set;}
    public string Title { get; set;}
    public bool IsDone { get; set;}

    public Note(int id, string title, bool isDone)
    {
        Id = id;
        Title = title;
        IsDone = isDone;
    }
};

public record CreateNoteRequest(string Title);

public record UpdateNoteRequest(string Title,bool IsDone);

[ApiController]
[Route("api/[controller]")]
public class NotesController : ControllerBase
{
    private static readonly List<Note> _notes = new()
    {
        new(1, "Разобраться с контроллерами", false),
        new(2, "Написать тест для поиска", true),
        new(3, "Тест фильтра по статусу", false),
        new(4, "Настроить Swagger", true)
    };

    [HttpGet]
    public ActionResult<IEnumerable<Note>> GetAll([FromQuery] bool? isDone,[FromQuery] string? search)
    {
        var notes = _notes.AsEnumerable();

        if (isDone is not null)
            notes = notes.Where(x => x.IsDone == isDone);
        
        if (search is not null)
            notes = notes.Where(x => x.Title.Contains(search,StringComparison.OrdinalIgnoreCase));


        return Ok(notes);
    }

    [HttpGet("{id:int}")]
    public ActionResult<Note> GetById(int id)
    {
        var note = _notes.FirstOrDefault(n => n.Id == id);
        return note is null ? NotFound() : Ok(note);
    }

    [HttpPost]
    public ActionResult<Note> Create([FromBody] CreateNoteRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Title))
            return BadRequest("Поле Title не может быть пустым");

        var nextId = _notes.Count == 0 ? 1 : _notes.Max(n => n.Id) + 1;
        var note = new Note(nextId, req.Title.Trim(), false);
        _notes.Add(note);

        return CreatedAtAction(nameof(GetById), new { id = note.Id }, note);
    }

    [HttpPut("{id:int}")]
    public ActionResult<Note> Update(int id, [FromBody] UpdateNoteRequest req)
    {
        var note = _notes.FirstOrDefault(x => x.Id == id);

        if (note is null)
            return NotFound("Нет такой записи");
        
        if (string.IsNullOrWhiteSpace(req.Title))
            return BadRequest("Поле тайтл пустое");
        
        note.Title = req.Title;
        note.IsDone = req.IsDone;
        
        return Ok(note);
    }

    [HttpDelete("{id:int}")]
    public ActionResult Delete(int id)
    {
        if (_notes.Find(x => x.Id == id) is null)
            return NotFound("Нет такой записи");
        
        _notes.RemoveAll(x => x.Id == id);
        return NoContent();
    }
}
