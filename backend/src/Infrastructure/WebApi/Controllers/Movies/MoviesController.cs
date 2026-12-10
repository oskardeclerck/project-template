using System.Net.Mime;
using Application.Movies;
using Application.Movies.Contracts.Data;
using Application.Shared.Pagination;
using Domaincrafters.Application;
using Infrastructure.WebApi.Controllers.Movies.CreateMovie;
using Infrastructure.WebApi.Controllers.Movies.GetMovieById;
using Infrastructure.WebApi.Controllers.Movies.GetMovies;
using Infrastructure.WebApi.Controllers.Movies.UpdateMovie;
using Infrastructure.WebApi.Controllers.Shared.Responses;
using Infrastructure.WebApi.ErrorHandling;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Infrastructure.WebApi.Controllers.Movies;

[ApiController]
[Route("api/[controller]")]
public sealed class MoviesController : ControllerBase
{
    [HttpPost(Name = nameof(CreateMovie))]
    [EndpointSummary("Create movie")]
    [EndpointDescription("Creates a new movie with the provided information.")]
    [Consumes(MediaTypeNames.Application.Json)]
    [ProducesResponseType<SingleResponse<CreateMovieResponse>>(
        StatusCodes.Status201Created,
        MediaTypeNames.Application.Json
    )]
    [ProducesResponseType<CustomProblemDetails>(
        StatusCodes.Status400BadRequest,
        MediaTypeNames.Application.ProblemJson
    )]
    [ProducesResponseType<CustomProblemDetails>( 
        StatusCodes.Status422UnprocessableEntity,
        MediaTypeNames.Application.ProblemJson
    )]
    public async Task<IActionResult> CreateMovie(
        [FromBody] CreateMovieRequest request,
        [FromServices] IUseCase<CreateMovieInput, Task<string>> useCase)
    {
        CreateMovieInput input = new(
            request.Title, 
            request.Description, 
            request.Genre, 
            request.Duration, 
            request.ReleaseDate
        );
        
        string result = await useCase.Execute(input);
        
        CreateMovieResponse response = new(result);
        
        return CreatedAtRoute(
            routeName: nameof(GetMovieById), 
            routeValues: new { id = response.Id },
            value: new SingleResponse<CreateMovieResponse>(response)
        );
    }

    [HttpGet(Name = nameof(GetMovies))]
    [EndpointSummary("Get movies")]
    [EndpointDescription("Gets movies.")]
    [ProducesResponseType<PagedResponse<GetMoviesItemResponse>>(
        StatusCodes.Status200OK,
        MediaTypeNames.Application.Json
    )]
    [ProducesResponseType<CustomProblemDetails>(
        StatusCodes.Status400BadRequest,
        MediaTypeNames.Application.ProblemJson
    )]
    public async Task<IActionResult> GetMovies(
        [FromQuery] GetMoviesRequest request,
        [FromServices] IUseCase<GetMoviesInput, Task<PagedResult<MovieData>>> useCase
        )
    {
        GetMoviesInput input = new(request.Search, request.PageNumber, request.PageSize);
        
        PagedResult<MovieData> result = await useCase.Execute(input);

        PagedResponse<GetMoviesItemResponse> response = new(
            result.Items.Select(md => new GetMoviesItemResponse(
                md.Id,
                md.Title,
                md.Description,
                md.Genre,
                md.Duration,
                md.ReleaseDate
            )).ToList(),
            new PaginationResponse(
                result.Pagination.PageNumber,
                result.Pagination.PageSize,
                result.TotalRecords,
                result.TotalPages
            )
        );

        return Ok(response);
    }
    
    [HttpGet("{id}", Name = nameof(GetMovieById))]
    [EndpointSummary("Get movie")]
    [EndpointDescription("Gets a movie.")]
    [ProducesResponseType<SingleResponse<GetMovieByIdResponse>>(
        StatusCodes.Status200OK,
        MediaTypeNames.Application.Json
    )]
    [ProducesResponseType<CustomProblemDetails>(
        StatusCodes.Status400BadRequest,
        MediaTypeNames.Application.ProblemJson
    )]
    [ProducesResponseType<CustomProblemDetails>(
        StatusCodes.Status404NotFound,
        MediaTypeNames.Application.ProblemJson
    )]
    public async Task<IActionResult> GetMovieById(
        [FromRoute(Name = "id")] string id,
        [FromServices] IUseCase<GetMovieByIdInput, Task<MovieData>> useCase)
    {
        GetMovieByIdInput input = new(id);

        MovieData result = await useCase.Execute(input);

        GetMovieByIdResponse response = new(
            result.Id,
            result.Title,
            result.Description,
            result.Genre,
            result.Duration,
            result.ReleaseDate
        );

        return Ok(new SingleResponse<GetMovieByIdResponse>(response));
    }

    [HttpPut("{id}", Name = nameof(UpdateMovie))]
    [EndpointSummary("Update movie")]
    [EndpointDescription("Updates an existing movie with the provided information.")]
    [ProducesResponseType( StatusCodes.Status204NoContent )]
    [ProducesResponseType<CustomProblemDetails>(
        StatusCodes.Status400BadRequest,
        MediaTypeNames.Application.ProblemJson
    )]
    [ProducesResponseType<CustomProblemDetails>(
        StatusCodes.Status404NotFound,
        MediaTypeNames.Application.ProblemJson
    )]
    [ProducesResponseType<CustomProblemDetails>( 
        StatusCodes.Status422UnprocessableEntity,
        MediaTypeNames.Application.ProblemJson
    )]
    public async Task<IActionResult> UpdateMovie(
        [FromRoute(Name = "id")] string id,
        [FromBody] UpdateMovieRequest request,
        [FromServices] IUseCase<UpdateMovieInput, Task> useCase)
    {
        UpdateMovieInput input = new(
            id,
            request.Title,
            request.Description,
            request.Genre,
            request.Duration,
            request.ReleaseDate
        );
        
        await useCase.Execute(input);
        
        return NoContent();
    }

    [HttpDelete("{id}", Name = nameof(DeleteMovie))]
    [EndpointSummary("Delete movie")]
    [EndpointDescription("Deletes a movie.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<CustomProblemDetails>(
        StatusCodes.Status400BadRequest,
        MediaTypeNames.Application.ProblemJson
    )]
    [ProducesResponseType<CustomProblemDetails>(
        StatusCodes.Status404NotFound,
        MediaTypeNames.Application.ProblemJson
    )]
    public async Task<IActionResult> DeleteMovie(
        [FromRoute(Name = "id")] string id,
        [FromServices] IUseCase<DeleteMovieInput, Task> useCase)
    {
        DeleteMovieInput input = new(id);

        await useCase.Execute(input);
        
        return NoContent();
    }
}
