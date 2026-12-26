// Runs C# in a separate worker, so a program that never ends cannot freeze the page.
import { dotnet } from './_framework/dotnet.js';
let run;
const ready = (async () => {
  const { getAssemblyExports, getConfig } = await dotnet.withDiagnosticTracing(false).create();
  run = (await getAssemblyExports(getConfig().mainAssemblyName)).Runner.Run;
  await run('{"a.cs":"Console.Write(1);"}', '', '', false, 1);   // warm up the compiler
  postMessage({ ready: true });
})().catch(e => postMessage({ failed: String(e) }));
onmessage = async ({ data }) => {
  await ready;
  postMessage({ started: data.id });
  try { postMessage({ id: data.id, ...JSON.parse(await run(JSON.stringify(data.files), data.input, data.culture || '', !!data.trace, data.seed || 1)) }); }
  catch (e) { postMessage({ id: data.id, ok: false, text: String(e), problems: [] }); }
};
