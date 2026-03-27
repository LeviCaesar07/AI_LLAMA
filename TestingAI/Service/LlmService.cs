using LLama;
using LLama.Common;

public class LlmService
{
    private readonly InteractiveExecutor _executor;

    public LlmService()
    {
        var parameters = new ModelParams("models/OCR_VLM-Qwen2.5VL-3B-final.Q4_K_S.gguf")
        //var parameters = new ModelParams("models/OCR_VLM-Qwen2.5VL-3B-final.mmproj-f16.gguf")
        {
            ContextSize = 4096,
            GpuLayerCount = 35,
        };

        var model = LLamaWeights.LoadFromFile(parameters);
        var context = model.CreateContext(parameters);

        _executor = new InteractiveExecutor(context);
    }

    public async Task<string> GenerateAsync(string prompt)
    {
        var inferenceParams = new InferenceParams
        {
            MaxTokens = 300,
            //Temperature = 0.7f
        };

        var result = "";

        await foreach (var token in _executor.InferAsync(prompt, inferenceParams))
        {
            result += token;
        }

        Console.WriteLine(result);
        return result;
    }
}