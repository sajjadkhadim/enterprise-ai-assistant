import { marked } from 'marked';
import DOMPurify from 'dompurify';

export function renderChatMarkdown(markdown: string): string {
  const html = marked.parse(markdown, {
    gfm: true,
    breaks: false,
  }) as string;

  const sanitizedHtml = DOMPurify.sanitize(html, {
    ADD_ATTR: ['class'],
  });

  const template = document.createElement('template');
  template.innerHTML = sanitizedHtml;

  template.content.querySelectorAll('pre > code').forEach((code) => {
    const pre = code.parentElement;

    if (!pre) {
      return;
    }

    const languageClass = Array.from(code.classList).find((className) =>
      className.startsWith('language-'),
    );

    const language = languageClass
      ? languageClass.substring('language-'.length)
      : 'code';

    const wrapper = document.createElement('div');
    wrapper.className = 'code-block';

    const toolbar = document.createElement('div');
    toolbar.className = 'code-toolbar';

    const label = document.createElement('span');
    label.className = 'code-language';
    label.textContent = language;

    const button = document.createElement('button');
    button.type = 'button';
    button.className = 'copy-code-button';
    button.textContent = 'Copy code';
    button.setAttribute('aria-label', 'Copy code block');

    toolbar.append(label, button);

    // Preserve the original pre/code content.
    const codePanel = pre.cloneNode(true);

    wrapper.append(toolbar, codePanel);
    pre.replaceWith(wrapper);
  });

  return template.innerHTML;
}
